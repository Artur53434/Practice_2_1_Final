using Finance.Application.Transactions.DTO;
using Finance.Application.Transactions.Validator;
using Finance.Domain.Constants;
using FluentValidation.Results;

namespace Finance.UnitTests.Application;

/// <summary>
/// Тесты валидатора запроса на изменение транзакции.
/// </summary>
public sealed class UpdateTransactionRequestValidatorTests
{
    private readonly UpdateTransactionRequestValidator _validator = new();

    [Fact]
    public void Validate_ValidRequest_IsValid()
    {
        var request = new UpdateTransactionRequest
        {
            Date = new DateOnly(2026, 12, 8),
            Amount = 999.50m,
            Comment = "Покупка со скидкой",
            ExpenseItemId = Guid.NewGuid(),
        };

        ValidationResult result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_NullComment_IsValid()
    {
        // Комментарий необязателен: null допустим, ограничение длины к нему не применяется.
        var request = new UpdateTransactionRequest
        {
            Date = new DateOnly(2026, 12, 8),
            Amount = 100m,
            Comment = null,
            ExpenseItemId = Guid.NewGuid(),
        };

        ValidationResult result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_DefaultDate_ReturnsError()
    {
        var request = new UpdateTransactionRequest
        {
            Amount = 100m,
            ExpenseItemId = Guid.NewGuid(),
        };

        ValidationResult result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, failure => failure.PropertyName == nameof(UpdateTransactionRequest.Date));
    }

    [Fact]
    public void Validate_NonPositiveAmount_ReturnsError()
    {
        var request = new UpdateTransactionRequest
        {
            Date = new DateOnly(2026, 12, 8),
            Amount = 0m,
            ExpenseItemId = Guid.NewGuid(),
        };

        ValidationResult result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, failure => failure.PropertyName == nameof(UpdateTransactionRequest.Amount));
    }

    [Fact]
    public void Validate_AmountWithThreeDecimals_ReturnsError()
    {
        var request = new UpdateTransactionRequest
        {
            Date = new DateOnly(2026, 12, 8),
            Amount = 10.005m,
            ExpenseItemId = Guid.NewGuid(),
        };

        ValidationResult result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, failure => failure.PropertyName == nameof(UpdateTransactionRequest.Amount));
    }

    [Fact]
    public void Validate_CommentAtMaxLength_IsValid()
    {
        // Граница допустимой длины: ровно MaxCommentLength символов ещё принимается.
        var request = new UpdateTransactionRequest
        {
            Date = new DateOnly(2026, 12, 8),
            Amount = 100m,
            Comment = new string('а', FinanceLimits.MaxCommentLength),
            ExpenseItemId = Guid.NewGuid(),
        };

        ValidationResult result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_CommentTooLong_ReturnsError()
    {
        var request = new UpdateTransactionRequest
        {
            Date = new DateOnly(2026, 12, 8),
            Amount = 100m,
            Comment = new string('а', FinanceLimits.MaxCommentLength + 1),
            ExpenseItemId = Guid.NewGuid(),
        };

        ValidationResult result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, failure => failure.PropertyName == nameof(UpdateTransactionRequest.Comment));
    }

    [Fact]
    public void Validate_EmptyExpenseItemId_ReturnsError()
    {
        var request = new UpdateTransactionRequest
        {
            Date = new DateOnly(2026, 12, 8),
            Amount = 100m,
            ExpenseItemId = Guid.Empty,
        };

        ValidationResult result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, failure => failure.PropertyName == nameof(UpdateTransactionRequest.ExpenseItemId));
    }
}
