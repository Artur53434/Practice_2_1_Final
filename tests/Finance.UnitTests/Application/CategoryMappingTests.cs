using Finance.Application.Categories.DTO;
using Finance.Application.Categories.Mapping;
using Finance.Domain.Entities;

namespace Finance.UnitTests.Application;

/// <summary>
/// Тесты явного маппинга категории в DTO ответа.
/// </summary>
public sealed class CategoryMappingTests
{
    [Fact]
    public void ToDto_WithActiveCategory_MapsAllFields()
    {
        var category = new Category("Продукты", 25_000.75m, isActive: true);

        CategoryResponse dto = category.ToDto();

        Assert.Equal(category.Id, dto.Id);
        Assert.Equal(category.Name, dto.Name);
        Assert.Equal(category.MonthlyBudget, dto.MonthlyBudget);
        Assert.True(dto.IsActive);
    }

    [Fact]
    public void ToDto_WithInactiveCategory_MapsIsActiveFalse()
    {
        var category = new Category("Развлечения", 3_000m, isActive: false);

        CategoryResponse dto = category.ToDto();

        Assert.False(dto.IsActive);
        Assert.Equal(3_000m, dto.MonthlyBudget);
    }

    [Fact]
    public void ToDto_NullCategory_ThrowsArgumentNullException()
    {
        // null! нужен, чтобы проверить защиту от null в публичном API маппинга.
        Category category = null!;

        Assert.Throws<ArgumentNullException>(() => category.ToDto());
    }
}
