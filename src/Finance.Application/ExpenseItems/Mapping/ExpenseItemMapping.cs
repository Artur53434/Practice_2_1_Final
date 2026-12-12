using Finance.Application.ExpenseItems.DTO;
using Finance.Domain.Entities;

namespace Finance.Application.ExpenseItems.Mapping;

/// <summary>
/// Явный маппинг статьи расходов в DTO ответа. AutoMapper не используется по требованию ТЗ.
/// </summary>
public static class ExpenseItemMapping
{
    /// <summary>
    /// Преобразует сущность статьи в DTO, беря название категории из навигационного свойства.
    /// </summary>
    /// <param name="expenseItem">Сущность статьи с загруженной категорией.</param>
    /// <returns>DTO статьи расходов.</returns>
    /// <exception cref="ArgumentNullException">Сущность не передана.</exception>
    public static ExpenseItemResponse ToDto(this ExpenseItem expenseItem)
    {
        ArgumentNullException.ThrowIfNull(expenseItem);

        return new ExpenseItemResponse(
            expenseItem.Id,
            expenseItem.Name,
            expenseItem.CategoryId,
            expenseItem.Category?.Name ?? string.Empty,
            expenseItem.IsActive);
    }

    /// <summary>
    /// Преобразует сущность статьи в DTO с явно указанным названием категории.
    /// Используется при создании и изменении, когда категория уже загружена сервисом.
    /// </summary>
    /// <param name="expenseItem">Сущность статьи.</param>
    /// <param name="categoryName">Название категории статьи.</param>
    /// <returns>DTO статьи расходов.</returns>
    /// <exception cref="ArgumentNullException">Сущность или название категории не переданы.</exception>
    public static ExpenseItemResponse ToDto(this ExpenseItem expenseItem, string categoryName)
    {
        ArgumentNullException.ThrowIfNull(expenseItem);
        ArgumentNullException.ThrowIfNull(categoryName);

        return new ExpenseItemResponse(
            expenseItem.Id,
            expenseItem.Name,
            expenseItem.CategoryId,
            categoryName,
            expenseItem.IsActive);
    }
}
