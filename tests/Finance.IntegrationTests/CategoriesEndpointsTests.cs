using System.Net;
using System.Net.Http.Json;
using Finance.Application.Categories.DTO;
using Finance.Application.ExpenseItems.DTO;
using Finance.IntegrationTests.Infrastructure;

namespace Finance.IntegrationTests;

/// <summary>
/// Интеграционные тесты контроллера категорий расходов: статус-коды, Location и запрет
/// удаления категории со статьями.
/// </summary>
public sealed class CategoriesEndpointsTests
{
    [Fact]
    public async Task CreateAsync_ValidRequest_ReturnsCreatedWithLocation()
    {
        using var factory = new FinanceApiFactory();
        using HttpClient client = factory.CreateClient();

        var request = new CreateCategoryRequest { Name = "Продукты", MonthlyBudget = 25_000m, IsActive = true };

        HttpResponseMessage response = await client.PostAsJsonAsync("/api/categories", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        CategoryResponse? created = await response.Content.ReadFromJsonAsync<CategoryResponse>(TestJsonOptions.Default);
        Assert.NotNull(created);
        Assert.Equal("Продукты", created.Name);
        Assert.Equal(25_000m, created.MonthlyBudget);
    }

    [Fact]
    public async Task CreateAsync_DuplicateNameIgnoringCase_ReturnsConflict()
    {
        using var factory = new FinanceApiFactory();
        using HttpClient client = factory.CreateClient();
        await CreateCategoryAsync(client, "Продукты", 10_000m);

        var duplicate = new CreateCategoryRequest { Name = "ПРОДУКТЫ", MonthlyBudget = 5_000m, IsActive = true };

        HttpResponseMessage response = await client.PostAsJsonAsync("/api/categories", duplicate);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task CreateAsync_EmptyName_ReturnsBadRequest()
    {
        using var factory = new FinanceApiFactory();
        using HttpClient client = factory.CreateClient();

        var request = new CreateCategoryRequest { Name = "   ", MonthlyBudget = 1_000m, IsActive = true };

        HttpResponseMessage response = await client.PostAsJsonAsync("/api/categories", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetByIdAsync_UnknownId_ReturnsNotFound()
    {
        using var factory = new FinanceApiFactory();
        using HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync($"/api/categories/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteAsync_CategoryWithExpenseItems_ReturnsConflict()
    {
        using var factory = new FinanceApiFactory();
        using HttpClient client = factory.CreateClient();
        CategoryResponse category = await CreateCategoryAsync(client, "Транспорт", 8_000m);
        await CreateExpenseItemAsync(client, category.Id, "Метро");

        HttpResponseMessage response = await client.DeleteAsync($"/api/categories/{category.Id}");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task DeleteAsync_EmptyCategory_ReturnsNoContent()
    {
        using var factory = new FinanceApiFactory();
        using HttpClient client = factory.CreateClient();
        CategoryResponse category = await CreateCategoryAsync(client, "Развлечения", 3_000m);

        HttpResponseMessage response = await client.DeleteAsync($"/api/categories/{category.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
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
