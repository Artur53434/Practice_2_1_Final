namespace Finance.Application.Transactions.DTO;

/// <summary>
/// Запрос на создание транзакции расхода.
/// </summary>
public sealed class CreateTransactionRequest
{
    /// <summary>
    /// Дата транзакции без времени, формат <c>yyyy-MM-dd</c>.
    /// </summary>
    /// <example>2026-12-07</example>
    public DateOnly Date { get; init; }

    /// <summary>
    /// Сумма расхода в рублях; строго больше нуля, не более двух знаков после запятой.
    /// Сумма всех транзакций за день не может превышать 1 000 000 ₽.
    /// </summary>
    /// <example>1499.99</example>
    public decimal Amount { get; init; }

    /// <summary>
    /// Комментарий к транзакции длиной до 200 символов; допускается <c>null</c>.
    /// </summary>
    /// <example>Покупка в супермаркете</example>
    public string? Comment { get; init; }

    /// <summary>
    /// Идентификатор статьи расхода; статья должна быть активной.
    /// </summary>
    /// <example>3fa85f64-5717-4562-b3fc-2c963f66afa6</example>
    public Guid ExpenseItemId { get; init; }
}
