using System.Net;
using System.Net.Http.Json;
using Finance.Application.Categories.DTO;
using Finance.Application.Common;
using Finance.Application.ExpenseItems.DTO;
using Finance.Application.Transactions.DTO;
using Finance.IntegrationTests.Infrastructure;

namespace Finance.IntegrationTests;

/// <summary>
/// Интеграционные тесты контроллера транзакций: создание, дневной лимит, «заморозка» статьи,
/// пагинация и коды ошибок.
/// </summary>
public sealed class TransactionsEndpointsTests
{
    private static readonly DateOnly TestDate = new(2026, 12, 7);

    [Fact]
    public async Task CreateAsync_ValidRequest_ReturnsCreated()
    {
        using var factory = new FinanceApiFactory();
        using HttpClient client = factory.CreateClient();
        ExpenseItemResponse expenseItem = await CreateExpenseItemAsync(client, "Продукты");

        var request = new CreateTransactionRequest
        {
            Date = TestDate,
            Amount = 1499.99m,
            Comment = "Супермаркет",
            ExpenseItemId = expenseItem.Id,
        };

        HttpResponseMessage response = await client.PostAsJsonAsync("/api/transactions", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        TransactionResponse? created = await response.Content.ReadFromJsonAsync<TransactionResponse>(TestJsonOptions.Default);
        Assert.NotNull(created);
        Assert.Equal(1499.99m, created.Amount);
        Assert.Equal(expenseItem.Id, created.ExpenseItemId);
    }

    [Fact]
    public async Task CreateAsync_InactiveExpenseItem_ReturnsConflict()
    {
        using var factory = new FinanceApiFactory();
        using HttpClient client = factory.CreateClient();
        ExpenseItemResponse expenseItem = await CreateExpenseItemAsync(client, "Отпуск", isActive: false);

        var request = new CreateTransactionRequest
        {
            Date = TestDate,
            Amount = 100m,
            ExpenseItemId = expenseItem.Id,
        };

        HttpResponseMessage response = await client.PostAsJsonAsync("/api/transactions", request);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task CreateAsync_ExceedsDailyLimit_ReturnsConflict()
    {
        using var factory = new FinanceApiFactory();
        using HttpClient client = factory.CreateClient();
        ExpenseItemResponse expenseItem = await CreateExpenseItemAsync(client, "Крупные траты");

        await PostTransactionAsync(client, expenseItem.Id, 999_999m);

        HttpResponseMessage response = await client.PostAsJsonAsync(
            "/api/transactions",
            new CreateTransactionRequest { Date = TestDate, Amount = 2m, ExpenseItemId = expenseItem.Id });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task CreateAsync_TotalEqualsDailyLimit_ReturnsCreated()
    {
        using var factory = new FinanceApiFactory();
        using HttpClient client = factory.CreateClient();
        ExpenseItemResponse expenseItem = await CreateExpenseItemAsync(client, "Крупные траты");

        await PostTransactionAsync(client, expenseItem.Id, 999_999m);

        HttpResponseMessage response = await client.PostAsJsonAsync(
            "/api/transactions",
            new CreateTransactionRequest { Date = TestDate, Amount = 1m, ExpenseItemId = expenseItem.Id });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task GetByIdAsync_UnknownId_ReturnsNotFound()
    {
        using var factory = new FinanceApiFactory();
        using HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync($"/api/transactions/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UpdateAsync_FrozenExpenseItemChanged_ReturnsConflict()
    {
        using var factory = new FinanceApiFactory();
        using HttpClient client = factory.CreateClient();
        ExpenseItemResponse frozenItem = await CreateExpenseItemAsync(client, "Отпуск");
        ExpenseItemResponse otherItem = await CreateExpenseItemAsync(client, "Продукты");
        TransactionResponse transaction = await PostTransactionAsync(client, frozenItem.Id, 500m);

        // Статья становится неактивной уже после создания транзакции — транзакция «замораживается».
        HttpResponseMessage deactivated = await client.PutAsJsonAsync(
            $"/api/expense-items/{frozenItem.Id}",
            new UpdateExpenseItemRequest
            {
                Name = frozenItem.Name,
                CategoryId = frozenItem.CategoryId,
                IsActive = false,
            });
        deactivated.EnsureSuccessStatusCode();

        var changeItemRequest = new UpdateTransactionRequest
        {
            Date = TestDate,
            Amount = 500m,
            Comment = "Перенос",
            ExpenseItemId = otherItem.Id,
        };

        HttpResponseMessage response = await client.PutAsJsonAsync($"/api/transactions/{transaction.Id}", changeItemRequest);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task UpdateAsync_FrozenExpenseItemKept_UpdatesAmount()
    {
        using var factory = new FinanceApiFactory();
        using HttpClient client = factory.CreateClient();
        ExpenseItemResponse frozenItem = await CreateExpenseItemAsync(client, "Отпуск");
        TransactionResponse transaction = await PostTransactionAsync(client, frozenItem.Id, 500m);

        HttpResponseMessage deactivated = await client.PutAsJsonAsync(
            $"/api/expense-items/{frozenItem.Id}",
            new UpdateExpenseItemRequest
            {
                Name = frozenItem.Name,
                CategoryId = frozenItem.CategoryId,
                IsActive = false,
            });
        deactivated.EnsureSuccessStatusCode();

        var updateRequest = new UpdateTransactionRequest
        {
            Date = TestDate,
            Amount = 750.50m,
            Comment = "Уточнение суммы",
            ExpenseItemId = frozenItem.Id,
        };

        HttpResponseMessage response = await client.PutAsJsonAsync($"/api/transactions/{transaction.Id}", updateRequest);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        TransactionResponse? updated = await response.Content.ReadFromJsonAsync<TransactionResponse>(TestJsonOptions.Default);
        Assert.NotNull(updated);
        Assert.Equal(750.50m, updated.Amount);
    }

    [Fact]
    public async Task GetPagedAsync_WithTransactions_ReturnsPageWithTotalCount()
    {
        using var factory = new FinanceApiFactory();
        using HttpClient client = factory.CreateClient();
        ExpenseItemResponse expenseItem = await CreateExpenseItemAsync(client, "Продукты");
        await PostTransactionAsync(client, expenseItem.Id, 100m);

        HttpResponseMessage response = await client.GetAsync($"/api/transactions?month=2026-12&page=1&pageSize=10");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        PagedResult<TransactionResponse>? page = await response.Content
            .ReadFromJsonAsync<PagedResult<TransactionResponse>>(TestJsonOptions.Default);

        Assert.NotNull(page);
        Assert.Equal(1, page.Page);
        Assert.Equal(10, page.PageSize);
        Assert.Equal(1, page.TotalCount);
        Assert.Single(page.Items);
    }

    [Fact]
    public async Task GetPagedAsync_DateAndMonthBothSpecified_ReturnsBadRequest()
    {
        using var factory = new FinanceApiFactory();
        using HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync("/api/transactions?date=2026-12-07&month=2026-12");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    /// <summary>
    /// Создаёт статью расхода в собственной категории.
    /// </summary>
    /// <param name="client">HTTP-клиент тестового хоста.</param>
    /// <param name="expenseItemName">Название статьи.</param>
    /// <param name="isActive">Признак активности статьи.</param>
    /// <returns>Созданная статья расхода.</returns>
    private static async Task<ExpenseItemResponse> CreateExpenseItemAsync(
        HttpClient client,
        string expenseItemName,
        bool isActive = true)
    {
        var categoryRequest = new CreateCategoryRequest
        {
            Name = $"Категория {expenseItemName} {Guid.NewGuid()}",
            MonthlyBudget = 10_000m,
            IsActive = true,
        };

        HttpResponseMessage categoryResponse = await client.PostAsJsonAsync("/api/categories", categoryRequest);
        categoryResponse.EnsureSuccessStatusCode();

        CategoryResponse? category = await categoryResponse.Content
            .ReadFromJsonAsync<CategoryResponse>(TestJsonOptions.Default);
        Assert.NotNull(category);

        var expenseItemRequest = new CreateExpenseItemRequest
        {
            Name = expenseItemName,
            CategoryId = category.Id,
            IsActive = isActive,
        };

        HttpResponseMessage expenseItemResponse = await client.PostAsJsonAsync("/api/expense-items", expenseItemRequest);
        expenseItemResponse.EnsureSuccessStatusCode();

        ExpenseItemResponse? expenseItem = await expenseItemResponse.Content
            .ReadFromJsonAsync<ExpenseItemResponse>(TestJsonOptions.Default);
        Assert.NotNull(expenseItem);

        return expenseItem;
    }

    /// <summary>
    /// Создаёт транзакцию на указанную дату и возвращает её представление.
    /// </summary>
    /// <param name="client">HTTP-клиент тестового хоста.</param>
    /// <param name="expenseItemId">Идентификатор статьи расхода.</param>
    /// <param name="amount">Сумма расхода.</param>
    /// <returns>Созданная транзакция.</returns>
    private static async Task<TransactionResponse> PostTransactionAsync(
        HttpClient client,
        Guid expenseItemId,
        decimal amount)
    {
        var request = new CreateTransactionRequest
        {
            Date = TestDate,
            Amount = amount,
            ExpenseItemId = expenseItemId,
        };

        HttpResponseMessage response = await client.PostAsJsonAsync("/api/transactions", request);
        response.EnsureSuccessStatusCode();

        TransactionResponse? created = await response.Content.ReadFromJsonAsync<TransactionResponse>(TestJsonOptions.Default);
        Assert.NotNull(created);

        return created;
    }
}
