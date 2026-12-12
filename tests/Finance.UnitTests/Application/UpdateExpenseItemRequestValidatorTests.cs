using Finance.Application.ExpenseItems.DTO;
using Finance.Application.ExpenseItems.Validator;
using Finance.Domain.Constants;
using FluentValidation.Results;

namespace Finance.UnitTests.Application;

/// <summary>
/// Тесты валидатора запроса на изменение статьи расходов.
/// </summary>
public sealed class UpdateExpenseItemRequestValidatorTests
{
    private readonly UpdateExpenseItemRequestValidator _validator = new();

    [Fact]
    public void Validate_ValidRequest_IsValid()
    {
        var request = new UpdateExpenseItemRequest
        {
            Name = "Молочные продукты и сыры",
            CategoryId = Guid.NewGuid(),
            IsActive = false,
        };

        ValidationResult result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_EmptyName_ReturnsError()
    {
        var request = new UpdateExpenseItemRequest
        {
            Name = string.Empty,
            CategoryId = Guid.NewGuid(),
        };

        ValidationResult result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, failure => failure.PropertyName == nameof(UpdateExpenseItemRequest.Name));
    }

    [Fact]
    public void Validate_NameAtMaxLength_IsValid()
    {
        var request = new UpdateExpenseItemRequest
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
        var request = new UpdateExpenseItemRequest
        {
            Name = new string('а', FinanceLimits.MaxNameLength + 1),
            CategoryId = Guid.NewGuid(),
        };

        ValidationResult result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, failure => failure.PropertyName == nameof(UpdateExpenseItemRequest.Name));
    }

    [Fact]
    public void Validate_EmptyCategoryId_ReturnsError()
    {
        var request = new UpdateExpenseItemRequest
        {
            Name = "Молочные продукты",
            CategoryId = Guid.Empty,
        };

        ValidationResult result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, failure => failure.PropertyName == nameof(UpdateExpenseItemRequest.CategoryId));
    }
}
