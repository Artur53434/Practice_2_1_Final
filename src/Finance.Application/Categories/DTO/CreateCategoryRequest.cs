namespace Finance.Application.Categories.DTO;

/// <summary>
/// Запрос на создание категории расходов.
/// </summary>
public sealed class CreateCategoryRequest
{
    /// <summary>
    /// Название категории; обязательно, от 1 до 100 символов, уникально без учёта регистра.
    /// </summary>
    /// <example>Продукты</example>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Месячный бюджет категории в рублях; не может быть отрицательным,
    /// допускается не более двух знаков после запятой.
    /// </summary>
    /// <example>25000.00</example>
    public decimal MonthlyBudget { get; init; }

    /// <summary>
    /// Признак участия категории в текущем бюджетировании.
    /// </summary>
    /// <example>true</example>
    public bool IsActive { get; init; } = true;
}
