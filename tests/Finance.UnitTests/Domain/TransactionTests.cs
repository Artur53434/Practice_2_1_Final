using Finance.Domain.Entities;
using Finance.Domain.Exceptions;

namespace Finance.UnitTests.Domain;

/// <summary>
/// Тесты инвариантов сущности транзакции: сумма, дата, комментарий и обязательная статья.
/// </summary>
public sealed class TransactionTests
{
    private static readonly DateOnly TestDate = new(2026, 12, 7);

    [Fact]
    public void Constructor_NonPositiveAmount_ThrowsValidationException()
    {
        Assert.Throws<ValidationException>(() => new Transaction(TestDate, 0m, null, Guid.NewGuid()));
    }

    [Fact]
    public void Constructor_AmountWithThreeDecimals_ThrowsValidationException()
    {
        Assert.Throws<ValidationException>(() => new Transaction(TestDate, 10.005m, null, Guid.NewGuid()));
    }

    [Fact]
    public void Constructor_EmptyExpenseItemId_ThrowsValidationException()
    {
        Assert.Throws<ValidationException>(() => new Transaction(TestDate, 100m, null, Guid.Empty));
    }

    [Fact]
    public void Constructor_DefaultDate_ThrowsValidationException()
    {
        Assert.Throws<ValidationException>(() => new Transaction(default, 100m, null, Guid.NewGuid()));
    }

    [Fact]
    public void Constructor_WhitespaceComment_NormalizesToNull()
    {
        var transaction = new Transaction(TestDate, 100m, "   ", Guid.NewGuid());

        Assert.Null(transaction.Comment);
    }

    [Fact]
    public void Constructor_ValidData_SetsProperties()
    {
        var expenseItemId = Guid.NewGuid();

        var transaction = new Transaction(TestDate, 1234.56m, " Обед ", expenseItemId);

        Assert.NotEqual(Guid.Empty, transaction.Id);
        Assert.Equal(TestDate, transaction.Date);
        Assert.Equal(1234.56m, transaction.Amount);
        Assert.Equal("Обед", transaction.Comment);
        Assert.Equal(expenseItemId, transaction.ExpenseItemId);
    }
}
