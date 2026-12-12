using System.Net;
using System.Net.Http.Json;
using Finance.Application.Categories.DTO;
using Finance.Application.ExpenseItems.DTO;
using Finance.Application.Transactions.DTO;
using Finance.IntegrationTests.Infrastructure;

namespace Finance.IntegrationTests;

/// <summary>
/// Интеграционные тесты контроллера статей расходов: привязка к категории,
/// уникальность названия и запрет удаления статьи с транзакциями.
/// </summary>
public sealed class ExpenseItemsEndpointsTests
{
    [Fact]
    public async Task CreateAsync_UnknownCategory_ReturnsNotFound()
    {
        using var factory = new FinanceApiFactory();
        using HttpClient client = factory.CreateClient();

        var request = new CreateExpenseItemRequest
        {
            Name = "Продукты",
            CategoryId = Guid.NewGuid(),
            IsActive = true,
        };

        HttpResponseMessage response = await client.PostAsJsonAsync("/api/expense-items", request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_ReturnsCreatedWithCategoryName()
    {
        using var factory = new FinanceApiFactory();
        using HttpClient client = factory.CreateClient();
        CategoryResponse category = await CreateCategoryAsync(client, "Питание", 20_000m);

        var request = new CreateExpenseItemRequest
        {
            Name = "Кафе",
            CategoryId = category.Id,
            IsActive = true,
        };

        HttpResponseMessage response = await client.PostAsJsonAsync("/api/expense-items", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        ExpenseItemResponse? created = await response.Content.ReadFromJsonAsync<ExpenseItemResponse>(TestJsonOptions.Default);
        Assert.NotNull(created);
        Assert.Equal("Кафе", created.Name);
        Assert.Equal("Питание", created.CategoryName);
    }

    [Fact]
    public async Task CreateAsync_DuplicateNameInCategory_ReturnsConflict()
    {
        using var factory = new FinanceApiFactory();
        using HttpClient client = factory.CreateClient();
        CategoryResponse category = await CreateCategoryAsync(client, "Дом", 15_000m);
        await CreateExpenseItemAsync(client, category.Id, "Хозтовары");

        var duplicate = new CreateExpenseItemRequest
        {
            Name = "хозтовары",
            CategoryId = category.Id,
            IsActive = true,
        };

        HttpResponseMessage response = await client.PostAsJsonAsync("/api/expense-items", duplicate);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task DeleteAsync_ItemWithTransactions_ReturnsConflict()
    {
        using var factory = new FinanceApiFactory();
        using HttpClient client = factory.CreateClient();
        CategoryResponse category = await CreateCategoryAsync(client, "Транспорт", 5_000m);
        ExpenseItemResponse expenseItem = await CreateExpenseItemAsync(client, category.Id, "Метро");

        var transaction = new CreateTransactionRequest
        {
            Date = new DateOnly(2026, 12, 7),
            Amount = 100m,
            Comment = "Поездка",
            ExpenseItemId = expenseItem.Id,
        };

        HttpResponseMessage created = await client.PostAsJsonAsync("/api/transactions", transaction);
        created.EnsureSuccessStatusCode();

        HttpResponseMessage response = await client.DeleteAsync($"/api/expense-items/{expenseItem.Id}");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    /// <summary>
    /// Создаёт категорию через API и возвращает её представление.
    /// </summary>
    /// <param name="client">HTTP-клиент тестового хоста.</param>
    /// <param name="name">Название категории.</param>
    /// <param name="monthlyBudget">Месячный бюджет категории.</param>
    /// <returns>Созданная категория.</returns>
    private static async Task<CategoryResponse> CreateCategoryAsync(
        HttpClient client,
        string name,
        decimal monthlyBudget)
    {
        var request = new CreateCategoryRequest { Name = name, MonthlyBudget = monthlyBudget, IsActive = true };

        HttpResponseMessage response = await client.PostAsJsonAsync("/api/categories", request);
        response.EnsureSuccessStatusCode();

        CategoryResponse? created = await response.Content.ReadFromJsonAsync<CategoryResponse>(TestJsonOptions.Default);
        Assert.NotNull(created);

        return created;
    }

    /// <summary>
    /// Создаёт статью расхода через API и возвращает её представление.
    /// </summary>
    /// <param name="client">HTTP-клиент тестового хоста.</param>
    /// <param name="categoryId">Идентификатор категории.</param>
    /// <param name="name">Название статьи.</param>
    /// <returns>Созданная статья расхода.</returns>
    private static async Task<ExpenseItemResponse> CreateExpenseItemAsync(
        HttpClient client,
        Guid categoryId,
        string name)
    {
        var request = new CreateExpenseItemRequest { Name = name, CategoryId = categoryId, IsActive = true };

        HttpResponseMessage response = await client.PostAsJsonAsync("/api/expense-items", request);
        response.EnsureSuccessStatusCode();

        ExpenseItemResponse? created = await response.Content.ReadFromJsonAsync<ExpenseItemResponse>(TestJsonOptions.Default);
        Assert.NotNull(created);

        return created;
    }
}
