using Finance.Application.Categories.DTO;
using Finance.Application.Categories.Validator;
using Finance.Domain.Constants;
using FluentValidation.Results;

namespace Finance.UnitTests.Application;

/// <summary>
/// Тесты валидатора запроса на изменение категории расходов.
/// </summary>
public sealed class UpdateCategoryRequestValidatorTests
{
    private readonly UpdateCategoryRequestValidator _validator = new();

    [Fact]
    public void Validate_ValidRequest_IsValid()
    {
        var request = new UpdateCategoryRequest
        {
            Name = "Продукты и бытовая химия",
            MonthlyBudget = 30_000m,
            IsActive = false,
        };

        ValidationResult result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_EmptyName_ReturnsError()
    {
        var request = new UpdateCategoryRequest
        {
            Name = string.Empty,
            MonthlyBudget = 1_000m,
        };

        ValidationResult result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, failure => failure.PropertyName == nameof(UpdateCategoryRequest.Name));
    }

    [Fact]
    public void Validate_NameAtMaxLength_IsValid()
    {
        var request = new UpdateCategoryRequest
        {
            Name = new string('а', FinanceLimits.MaxNameLength),
            MonthlyBudget = 1_000m,
        };

        ValidationResult result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_NameExceedingMaxLength_ReturnsError()
    {
        var request = new UpdateCategoryRequest
        {
            Name = new string('а', FinanceLimits.MaxNameLength + 1),
            MonthlyBudget = 1_000m,
        };

        ValidationResult result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, failure => failure.PropertyName == nameof(UpdateCategoryRequest.Name));
    }

    [Fact]
    public void Validate_NegativeMonthlyBudget_ReturnsError()
    {
        var request = new UpdateCategoryRequest
        {
            Name = "Продукты",
            MonthlyBudget = -100m,
        };

        ValidationResult result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, failure => failure.PropertyName == nameof(UpdateCategoryRequest.MonthlyBudget));
    }

    [Fact]
    public void Validate_MonthlyBudgetWithThreeDecimals_ReturnsError()
    {
        var request = new UpdateCategoryRequest
        {
            Name = "Продукты",
            MonthlyBudget = 999.999m,
        };

        ValidationResult result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, failure => failure.PropertyName == nameof(UpdateCategoryRequest.MonthlyBudget));
    }
}
