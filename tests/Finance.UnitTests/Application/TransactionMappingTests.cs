using Finance.Application.Transactions.DTO;
using Finance.Application.Transactions.Mapping;
using Finance.Domain.Entities;

namespace Finance.UnitTests.Application;

/// <summary>
/// Тесты явного маппинга транзакции в DTO ответа.
/// </summary>
public sealed class TransactionMappingTests
{
    [Fact]
    public void ToDto_WithExpenseItem_MapsExpenseItemFields()
    {
        var expenseItem = new ExpenseItem("Продукты", Guid.NewGuid(), isActive: true);
        var transaction = new Transaction(new DateOnly(2026, 12, 7), 500.25m, "Пятёрочка", expenseItem.Id);

        TransactionResponse dto = transaction.ToDto(expenseItem);

        Assert.Equal(transaction.Id, dto.Id);
        Assert.Equal(transaction.Date, dto.Date);
        Assert.Equal(transaction.Amount, dto.Amount);
        Assert.Equal(transaction.Comment, dto.Comment);
        Assert.Equal(expenseItem.Id, dto.ExpenseItemId);
        Assert.Equal(expenseItem.Name, dto.ExpenseItemName);
        Assert.Equal(expenseItem.CategoryId, dto.CategoryId);
    }

    [Fact]
    public void ToDto_WithoutLoadedNavigation_ReturnsEmptyNames()
    {
        var transaction = new Transaction(new DateOnly(2026, 12, 7), 100m, null, Guid.NewGuid());

        TransactionResponse dto = transaction.ToDto();

        Assert.Equal(string.Empty, dto.ExpenseItemName);
        Assert.Equal(string.Empty, dto.CategoryName);
        Assert.Equal(Guid.Empty, dto.CategoryId);
    }
}
