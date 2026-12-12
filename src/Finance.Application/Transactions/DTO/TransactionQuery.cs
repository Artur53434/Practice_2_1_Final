namespace Finance.Application.Transactions.DTO;

/// <summary>
/// Параметры запроса списка транзакций: фильтр по дню или месяцу и пагинация.
/// Если не задан ни <see cref="Date"/>, ни <see cref="Month"/>, возвращаются транзакции за всё время.
/// </summary>
public sealed class TransactionQuery
{
    /// <summary>
    /// Конкретный день в формате <c>yyyy-MM-dd</c>; взаимоисключающий с <see cref="Month"/>.
    /// </summary>
    /// <example>2026-12-07</example>
    public DateOnly? Date { get; init; }

    /// <summary>
    /// Месяц в формате <c>yyyy-MM</c>; взаимоисключающий с <see cref="Date"/>.
    /// </summary>
    /// <example>2026-12</example>
    public string? Month { get; init; }

    /// <summary>
    /// Номер страницы, начиная с 1; по умолчанию 1.
    /// </summary>
    /// <example>1</example>
    public int? Page { get; init; }

    /// <summary>
    /// Размер страницы от 1 до 100; по умолчанию 20.
    /// </summary>
    /// <example>20</example>
    public int? PageSize { get; init; }
}
