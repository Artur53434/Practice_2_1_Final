using Finance.Application.ExpenseItems.DTO;
using Finance.Application.ExpenseItems.Mapping;
using Finance.Domain.Entities;

namespace Finance.UnitTests.Application;

/// <summary>
/// Тесты явного маппинга статьи расходов в DTO ответа.
/// </summary>
public sealed class ExpenseItemMappingTests
{
    [Fact]
    public void ToDto_WithExplicitCategoryName_MapsAllFields()
    {
        var categoryId = Guid.NewGuid();
        var expenseItem = new ExpenseItem("Молочные продукты", categoryId, isActive: true);

        ExpenseItemResponse dto = expenseItem.ToDto("Продукты");

        Assert.Equal(expenseItem.Id, dto.Id);
        Assert.Equal(expenseItem.Name, dto.Name);
        Assert.Equal(categoryId, dto.CategoryId);
        Assert.Equal("Продукты", dto.CategoryName);
        Assert.True(dto.IsActive);
    }

    [Fact]
    public void ToDto_WithInactiveExpenseItem_MapsIsActiveFalse()
    {
        var categoryId = Guid.NewGuid();
        var expenseItem = new ExpenseItem("Такси", categoryId, isActive: false);

        ExpenseItemResponse dto = expenseItem.ToDto("Транспорт");

        Assert.False(dto.IsActive);
        Assert.Equal(categoryId, dto.CategoryId);
    }

    [Fact]
    public void ToDto_WithoutLoadedCategory_ReturnsEmptyCategoryName()
    {
        // Навигационное свойство заполняет только EF Core, поэтому без загрузки категории
        // имя категории должно деградировать в пустую строку, а не в null.
        var expenseItem = new ExpenseItem("Молочные продукты", Guid.NewGuid(), isActive: true);

        ExpenseItemResponse dto = expenseItem.ToDto();

        Assert.Equal(string.Empty, dto.CategoryName);
    }

    [Fact]
    public void ToDto_WithNullCategoryName_ThrowsArgumentNullException()
    {
        var expenseItem = new ExpenseItem("Молочные продукты", Guid.NewGuid(), isActive: true);

        // null! нужен, чтобы проверить защиту от null в публичном API маппинга.
        Assert.Throws<ArgumentNullException>(() => expenseItem.ToDto(null!));
    }

    [Fact]
    public void ToDto_NullExpenseItem_ThrowsArgumentNullException()
    {
        // null! нужен, чтобы проверить защиту от null в публичном API маппинга.
        ExpenseItem expenseItem = null!;

        Assert.Throws<ArgumentNullException>(() => expenseItem.ToDto("Продукты"));
    }
}
