using Finance.Application.Categories.DTO;
using Finance.Application.Categories.Validator;
using Finance.Domain.Constants;
using FluentValidation.Results;

namespace Finance.UnitTests.Application;

/// <summary>
/// Тесты валидатора запроса на создание категории расходов.
/// </summary>
public sealed class CreateCategoryRequestValidatorTests
{
    private readonly CreateCategoryRequestValidator _validator = new();

    [Fact]
    public void Validate_ValidRequest_IsValid()
    {
        var request = new CreateCategoryRequest
        {
            Name = "Продукты",
            MonthlyBudget = 25_000.50m,
            IsActive = true,
        };

        ValidationResult result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_EmptyName_ReturnsError()
    {
        var request = new CreateCategoryRequest
        {
            Name = string.Empty,
            MonthlyBudget = 1_000m,
        };

        ValidationResult result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, failure => failure.PropertyName == nameof(CreateCategoryRequest.Name));
    }

    [Fact]
    public void Validate_NameAtMaxLength_IsValid()
    {
        // Граница допустимой длины: ровно MaxNameLength символов ещё принимается.
        var request = new CreateCategoryRequest
        {
            Name = new string('а', FinanceLimits.MaxNameLength),
            MonthlyBudget = 0m,
        };

        ValidationResult result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_NameExceedingMaxLength_ReturnsError()
    {
        var request = new CreateCategoryRequest
        {
            Name = new string('а', FinanceLimits.MaxNameLength + 1),
            MonthlyBudget = 0m,
        };

        ValidationResult result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, failure => failure.PropertyName == nameof(CreateCategoryRequest.Name));
    }

    [Fact]
    public void Validate_NegativeMonthlyBudget_ReturnsError()
    {
        var request = new CreateCategoryRequest
        {
            Name = "Продукты",
            MonthlyBudget = -0.01m,
        };

        ValidationResult result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, failure => failure.PropertyName == nameof(CreateCategoryRequest.MonthlyBudget));
    }

    [Fact]
    public void Validate_ZeroMonthlyBudget_IsValid()
    {
        // Бюджет не задан — допустимо: категория может существовать без ограничения.
        var request = new CreateCategoryRequest
        {
            Name = "Продукты",
            MonthlyBudget = 0m,
        };

        ValidationResult result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_MonthlyBudgetWithThreeDecimals_ReturnsError()
    {
        var request = new CreateCategoryRequest
        {
            Name = "Продукты",
            MonthlyBudget = 10.005m,
        };

        ValidationResult result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, failure => failure.PropertyName == nameof(CreateCategoryRequest.MonthlyBudget));
    }
}
