namespace Finance.Application.Categories.DTO;

/// <summary>
/// Запрос на изменение категории расходов (полная замена изменяемых полей).
/// </summary>
public sealed class UpdateCategoryRequest
{
    /// <summary>
    /// Новое название категории; обязательно, от 1 до 100 символов, уникально без учёта регистра.
    /// </summary>
    /// <example>Продукты и бытовая химия</example>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Новый месячный бюджет категории в рублях; не может быть отрицательным,
    /// допускается не более двух знаков после запятой.
    /// </summary>
    /// <example>30000.00</example>
    public decimal MonthlyBudget { get; init; }

    /// <summary>
    /// Новый признак участия категории в текущем бюджетировании.
    /// </summary>
    /// <example>false</example>
    public bool IsActive { get; init; }
}
