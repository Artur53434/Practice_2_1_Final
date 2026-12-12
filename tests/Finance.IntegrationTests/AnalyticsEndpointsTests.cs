using System.Net;
using System.Net.Http.Json;
using Finance.Application.Analytics.DTO;
using Finance.Application.Categories.DTO;
using Finance.Application.ExpenseItems.DTO;
using Finance.Application.Transactions.DTO;
using Finance.Domain.Enums;
using Finance.IntegrationTests.Infrastructure;

namespace Finance.IntegrationTests;

/// <summary>
/// Интеграционные тесты аналитики: стикер дня по суммарным тратам и отчёт месяца
/// «факт против бюджета» по категориям.
/// </summary>
public sealed class AnalyticsEndpointsTests
{
    private static readonly DateOnly TestDate = new(2026, 12, 7);

    [Theory]
    [InlineData("300", DaySticker.Green)]
    [InlineData("500", DaySticker.Yellow)]
    [InlineData("2000", DaySticker.Yellow)]
    [InlineData("2000.01", DaySticker.Red)]
    public async Task GetDailyAsync_AmountWithinRange_ReturnsExpectedSticker(string amountText, DaySticker expectedSticker)
    {
        using var factory = new FinanceApiFactory();
        using HttpClient client = factory.CreateClient();
        ExpenseItemResponse expenseItem = await CreateExpenseItemAsync(client, "Продукты");
        decimal amount = decimal.Parse(amountText, System.Globalization.CultureInfo.InvariantCulture);
        await PostTransactionAsync(client, expenseItem.Id, amount);

        HttpResponseMessage response = await client.GetAsync("/api/analytics/daily?date=2026-12-07");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        DailyAnalyticsResponse? analytics = await response.Content
            .ReadFromJsonAsync<DailyAnalyticsResponse>(TestJsonOptions.Default);

        Assert.NotNull(analytics);
        Assert.Equal(TestDate, analytics.Date);
        Assert.Equal(amount, analytics.TotalAmount);
        Assert.Equal(expectedSticker, analytics.Sticker);
    }

    [Fact]
    public async Task GetMonthlyAsync_CategoryWithBudgetAndExpenses_ReturnsFactAndRemaining()
    {
        using var factory = new FinanceApiFactory();
        using HttpClient client = factory.CreateClient();
        ExpenseItemResponse expenseItem = await CreateExpenseItemAsync(client, "Продукты", monthlyBudget: 10_000m);
        await PostTransactionAsync(client, expenseItem.Id, 2_500m);

        HttpResponseMessage response = await client.GetAsync("/api/analytics/monthly?month=2026-12");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        MonthlyAnalyticsResponse? analytics = await response.Content
            .ReadFromJsonAsync<MonthlyAnalyticsResponse>(TestJsonOptions.Default);

        Assert.NotNull(analytics);
        Assert.Equal("2026-12", analytics.Month);
        Assert.Equal(10_000m, analytics.TotalBudget);
        Assert.Equal(2_500m, analytics.TotalActual);

        CategoryBudgetResponse category = Assert.Single(analytics.Categories);
        Assert.Equal(10_000m, category.MonthlyBudget);
        Assert.Equal(2_500m, category.ActualTotal);
        Assert.Equal(7_500m, category.Remaining);
    }

    [Fact]
    public async Task GetMonthlyAsync_InvalidMonthFormat_ReturnsBadRequest()
    {
        using var factory = new FinanceApiFactory();
        using HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync("/api/analytics/monthly?month=2026-13");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetByCategory_ExistingTransactions_Returns200WithCategoriesSortedByAmount()
    {
        using var factory = new FinanceApiFactory();
        using HttpClient client = factory.CreateClient();
        ExpenseItemResponse groceries = await CreateExpenseItemAsync(client, "Продукты");
        ExpenseItemResponse taxi = await CreateExpenseItemAsync(client, "Такси");
        await PostTransactionAsync(client, groceries.Id, 300m);
        await PostTransactionAsync(client, taxi.Id, 700m);

        HttpResponseMessage response = await client.GetAsync("/api/analytics/by-category?date=2026-12-07");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        CategoryBreakdownResponse? breakdown = await response.Content
            .ReadFromJsonAsync<CategoryBreakdownResponse>(TestJsonOptions.Default);

        Assert.NotNull(breakdown);
        Assert.Equal(TestDate, breakdown.Date);
        Assert.Equal(1_000m, breakdown.TotalAmount);
        Assert.Equal(2, breakdown.Categories.Count);
        Assert.Equal(700m, breakdown.Categories[0].Amount);
        Assert.Equal(300m, breakdown.Categories[1].Amount);
    }

    [Fact]
    public async Task GetByCategory_EmptyDay_Returns200WithEmptyCategories()
    {
        using var factory = new FinanceApiFactory();
        using HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync("/api/analytics/by-category?date=2026-12-07");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        CategoryBreakdownResponse? breakdown = await response.Content
            .ReadFromJsonAsync<CategoryBreakdownResponse>(TestJsonOptions.Default);

        Assert.NotNull(breakdown);
        Assert.Equal(TestDate, breakdown.Date);
        Assert.Equal(0m, breakdown.TotalAmount);
        Assert.Empty(breakdown.Categories);
    }

    [Fact]
    public async Task GetByCategory_MalformedDate_ReturnsBadRequest()
    {
        using var factory = new FinanceApiFactory();
        using HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync("/api/analytics/by-category?date=not-a-date");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetDailySeries_ValidMonth_Returns200WithEveryDayOfMonth()
    {
        using var factory = new FinanceApiFactory();
        using HttpClient client = factory.CreateClient();
        ExpenseItemResponse expenseItem = await CreateExpenseItemAsync(client, "Продукты");
        await PostTransactionAsync(client, expenseItem.Id, 700m, new DateOnly(2026, 12, 3));

        HttpResponseMessage response = await client.GetAsync("/api/analytics/daily-series?month=2026-12");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        DailySeriesResponse? series = await response.Content
            .ReadFromJsonAsync<DailySeriesResponse>(TestJsonOptions.Default);

        Assert.NotNull(series);
        Assert.Equal("2026-12", series.Month);
        Assert.Equal(31, series.Days.Count);
        Assert.Equal(new DateOnly(2026, 12, 1), series.Days[0].Date);
        Assert.Equal(new DateOnly(2026, 12, 31), series.Days[30].Date);
        Assert.Equal(0m, series.Days[0].Amount);
        Assert.Equal(700m, series.Days[2].Amount);
        Assert.Equal(700m, series.TotalAmount);
    }

    [Fact]
    public async Task GetDailySeries_MonthWithoutTransactions_Returns200WithZeroAmounts()
    {
        using var factory = new FinanceApiFactory();
        using HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync("/api/analytics/daily-series?month=2026-11");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        DailySeriesResponse? series = await response.Content
            .ReadFromJsonAsync<DailySeriesResponse>(TestJsonOptions.Default);

        Assert.NotNull(series);
        Assert.Equal(30, series.Days.Count);
        Assert.Equal(0m, series.TotalAmount);
        Assert.All(series.Days, day => Assert.Equal(DaySticker.Green, day.Sticker));
    }

    [Fact]
    public async Task GetDailySeries_MalformedMonth_ReturnsBadRequest()
    {
        using var factory = new FinanceApiFactory();
        using HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync("/api/analytics/daily-series?month=2026-13");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    /// <summary>
    /// Создаёт категорию и статью расхода для аналитики.
    /// </summary>
    /// <param name="client">HTTP-клиент тестового хоста.</param>
    /// <param name="expenseItemName">Название статьи.</param>
    /// <param name="monthlyBudget">Месячный бюджет категории.</param>
    /// <returns>Созданная статья расхода.</returns>
    private static async Task<ExpenseItemResponse> CreateExpenseItemAsync(
        HttpClient client,
        string expenseItemName,
        decimal monthlyBudget = 5_000m)
    {
        var categoryRequest = new CreateCategoryRequest
        {
            Name = $"Категория {expenseItemName} {Guid.NewGuid()}",
            MonthlyBudget = monthlyBudget,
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
            IsActive = true,
        };

        HttpResponseMessage expenseItemResponse = await client.PostAsJsonAsync("/api/expense-items", expenseItemRequest);
        expenseItemResponse.EnsureSuccessStatusCode();

        ExpenseItemResponse? expenseItem = await expenseItemResponse.Content
            .ReadFromJsonAsync<ExpenseItemResponse>(TestJsonOptions.Default);
        Assert.NotNull(expenseItem);

        return expenseItem;
    }

    /// <summary>
    /// Создаёт транзакцию на тестовую дату.
    /// </summary>
    /// <param name="client">HTTP-клиент тестового хоста.</param>
    /// <param name="expenseItemId">Идентификатор статьи расхода.</param>
    /// <param name="amount">Сумма расхода.</param>
    /// <returns>Задача, завершающаяся после создания транзакции.</returns>
    private static Task PostTransactionAsync(HttpClient client, Guid expenseItemId, decimal amount)
    {
        return PostTransactionAsync(client, expenseItemId, amount, TestDate);
    }

    /// <summary>
    /// Создаёт транзакцию на указанную дату.
    /// </summary>
    /// <param name="client">HTTP-клиент тестового хоста.</param>
    /// <param name="expenseItemId">Идентификатор статьи расхода.</param>
    /// <param name="amount">Сумма расхода.</param>
    /// <param name="date">Дата транзакции.</param>
    /// <returns>Задача, завершающаяся после создания транзакции.</returns>
    private static async Task PostTransactionAsync(
        HttpClient client,
        Guid expenseItemId,
        decimal amount,
        DateOnly date)
    {
        var request = new CreateTransactionRequest
        {
            Date = date,
            Amount = amount,
            ExpenseItemId = expenseItemId,
        };

        HttpResponseMessage response = await client.PostAsJsonAsync("/api/transactions", request);
        response.EnsureSuccessStatusCode();
    }
}
