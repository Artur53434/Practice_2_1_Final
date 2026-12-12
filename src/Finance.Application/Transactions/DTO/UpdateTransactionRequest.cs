namespace Finance.Application.Transactions.DTO;

/// <summary>
/// Запрос на изменение транзакции расхода (полная замена изменяемых полей).
/// Если статья транзакции стала неактивной, менять <see cref="ExpenseItemId"/> запрещено.
/// </summary>
public sealed class UpdateTransactionRequest
{
    /// <summary>
    /// Новая дата транзакции без времени, формат <c>yyyy-MM-dd</c>.
    /// </summary>
    /// <example>2026-12-08</example>
    public DateOnly Date { get; init; }

    /// <summary>
    /// Новая сумма расхода в рублях; строго больше нуля, не более двух знаков после запятой.
    /// </summary>
    /// <example>999.50</example>
    public decimal Amount { get; init; }

    /// <summary>
    /// Новый комментарий длиной до 200 символов; допускается <c>null</c>.
    /// </summary>
    /// <example>Покупка со скидкой</example>
    public string? Comment { get; init; }

    /// <summary>
    /// Идентификатор статьи расхода. Для «замороженной» транзакции должен совпадать с текущим.
    /// </summary>
    /// <example>3fa85f64-5717-4562-b3fc-2c963f66afa6</example>
    public Guid ExpenseItemId { get; init; }
}
