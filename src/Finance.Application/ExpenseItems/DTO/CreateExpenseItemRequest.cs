namespace Finance.Application.ExpenseItems.DTO;

/// <summary>
/// Запрос на создание статьи расходов.
/// </summary>
public sealed class CreateExpenseItemRequest
{
    /// <summary>
    /// Название статьи; обязательно, от 1 до 100 символов, уникально внутри категории.
    /// </summary>
    /// <example>Молочные продукты</example>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Идентификатор категории, к которой относится статья; обязателен.
    /// </summary>
    /// <example>3fa85f64-5717-4562-b3fc-2c963f66afa6</example>
    public Guid CategoryId { get; init; }

    /// <summary>
    /// Признак того, что статья используется в текущий момент.
    /// Только активную статью можно указать при создании транзакции.
    /// </summary>
    /// <example>true</example>
    public bool IsActive { get; init; } = true;
}
