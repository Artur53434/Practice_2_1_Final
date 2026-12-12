namespace Finance.Application.ExpenseItems.DTO;

/// <summary>
/// Запрос на изменение статьи расходов (полная замена изменяемых полей).
/// </summary>
public sealed class UpdateExpenseItemRequest
{
    /// <summary>
    /// Новое название статьи; обязательно, от 1 до 100 символов, уникально внутри категории.
    /// </summary>
    /// <example>Молочные продукты и сыры</example>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Новый идентификатор категории статьи; обязателен.
    /// </summary>
    /// <example>3fa85f64-5717-4562-b3fc-2c963f66afa6</example>
    public Guid CategoryId { get; init; }

    /// <summary>
    /// Новый признак активности статьи.
    /// </summary>
    /// <example>false</example>
    public bool IsActive { get; init; }
}
