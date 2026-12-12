using Finance.Application.Transactions.DTO;
using Finance.Application.Transactions.Validator;
using FluentValidation.Results;

namespace Finance.UnitTests.Application;

/// <summary>
/// Тесты валидатора запроса на создание транзакции.
/// </summary>
public sealed class CreateTransactionRequestValidatorTests
{
    private readonly CreateTransactionRequestValidator _validator = new();

    [Fact]
    public void Validate_ValidRequest_IsValid()
    {
        var request = new CreateTransactionRequest
        {
            Date = new DateOnly(2026, 12, 7),
            Amount = 1499.99m,
            Comment = "Покупка в супермаркете",
            ExpenseItemId = Guid.NewGuid(),
        };

        ValidationResult result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_DefaultDate_ReturnsError()
    {
        var request = new CreateTransactionRequest
        {
            Amount = 100m,
            ExpenseItemId = Guid.NewGuid(),
        };

        ValidationResult result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, failure => failure.PropertyName == nameof(CreateTransactionRequest.Date));
    }

    [Fact]
    public void Validate_NonPositiveAmount_ReturnsError()
    {
        var request = new CreateTransactionRequest
        {
            Date = new DateOnly(2026, 12, 7),
            Amount = 0m,
            ExpenseItemId = Guid.NewGuid(),
        };

        ValidationResult result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, failure => failure.PropertyName == nameof(CreateTransactionRequest.Amount));
    }

    [Fact]
    public void Validate_AmountWithThreeDecimals_ReturnsError()
    {
        var request = new CreateTransactionRequest
        {
            Date = new DateOnly(2026, 12, 7),
            Amount = 10.005m,
            ExpenseItemId = Guid.NewGuid(),
        };

        ValidationResult result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, failure => failure.PropertyName == nameof(CreateTransactionRequest.Amount));
    }

    [Fact]
    public void Validate_CommentTooLong_ReturnsError()
    {
        var request = new CreateTransactionRequest
        {
            Date = new DateOnly(2026, 12, 7),
            Amount = 100m,
            Comment = new string('а', 201),
            ExpenseItemId = Guid.NewGuid(),
        };

        ValidationResult result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, failure => failure.PropertyName == nameof(CreateTransactionRequest.Comment));
    }

    [Fact]
    public void Validate_EmptyExpenseItemId_ReturnsError()
    {
        var request = new CreateTransactionRequest
        {
            Date = new DateOnly(2026, 12, 7),
            Amount = 100m,
            ExpenseItemId = Guid.Empty,
        };

        ValidationResult result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, failure => failure.PropertyName == nameof(CreateTransactionRequest.ExpenseItemId));
    }
}
