using Finance.Application.Categories.DTO;
using Finance.Domain.Entities;

namespace Finance.Application.Categories.Mapping;

/// <summary>
/// Явный маппинг категории в DTO ответа. AutoMapper не используется по требованию ТЗ.
/// </summary>
public static class CategoryMapping
{
    /// <summary>
    /// Преобразует сущность категории в DTO ответа.
    /// </summary>
    /// <param name="category">Сущность категории.</param>
    /// <returns>DTO категории.</returns>
    /// <exception cref="ArgumentNullException">Сущность не передана.</exception>
    public static CategoryResponse ToDto(this Category category)
    {
        ArgumentNullException.ThrowIfNull(category);

        return new CategoryResponse(category.Id, category.Name, category.MonthlyBudget, category.IsActive);
    }
}
