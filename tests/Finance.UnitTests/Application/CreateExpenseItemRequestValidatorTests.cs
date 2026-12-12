using Finance.Application.ExpenseItems.DTO;
using Finance.Application.ExpenseItems.Validator;
using Finance.Domain.Constants;
using FluentValidation.Results;

namespace Finance.UnitTests.Application;

/// <summary>
/// Тесты валидатора запроса на создание статьи расходов.
/// </summary>
public sealed class CreateExpenseItemRequestValidatorTests
{
    private readonly CreateExpenseItemRequestValidator _validator = new();

    [Fact]
    public void Validate_ValidRequest_IsValid()
    {
        var request = new CreateExpenseItemRequest
        {
            Name = "Обед в столовой",
            CategoryId = Guid.NewGuid(),
            IsActive = true,
        };

        ValidationResult result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_EmptyName_ReturnsError()
    {
        var request = new CreateExpenseItemRequest
        {
            Name = string.Empty,
            CategoryId = Guid.NewGuid(),
        };

        ValidationResult result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, failure => failure.PropertyName == nameof(CreateExpenseItemRequest.Name));
    }

    [Fact]
    public void Validate_NameAtMaxLength_IsValid()
    {
        // Граница допустимой длины: ровно MaxNameLength символов ещё принимается.
        var request = new CreateExpenseItemRequest
        {
            Name = new string('а', FinanceLimits.MaxNameLength),
            CategoryId = Guid.NewGuid(),
        };

        ValidationResult result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_NameExceedingMaxLength_ReturnsError()
    {
        var request = new CreateExpenseItemRequest
        {
            Name = new string('а', FinanceLimits.MaxNameLength + 1),
            CategoryId = Guid.NewGuid(),
        };

        ValidationResult result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, failure => failure.PropertyName == nameof(CreateExpenseItemRequest.Name));
    }

    [Fact]
    public void Validate_EmptyCategoryId_ReturnsError()
    {
        var request = new CreateExpenseItemRequest
        {
            Name = "Обед в столовой",
            CategoryId = Guid.Empty,
        };

        ValidationResult result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, failure => failure.PropertyName == nameof(CreateExpenseItemRequest.CategoryId));
    }
}
