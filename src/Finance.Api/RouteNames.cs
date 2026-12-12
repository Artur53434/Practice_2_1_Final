namespace Finance.Api;

/// <summary>
/// Имена маршрутов API, используемые для генерации заголовка <c>Location</c>
/// в ответах <c>201 Created</c>. Имена заданы явно, потому что MVC отбрасывает
/// суффикс <c>Async</c> у имён действий, и ссылка по <c>nameof</c> не находится.
/// </summary>
public static class RouteNames
{
    /// <summary>
    /// Маршрут получения категории расходов по идентификатору.
    /// </summary>
    public const string GetCategoryById = "GetCategoryById";

    /// <summary>
    /// Маршрут получения статьи расходов по идентификатору.
    /// </summary>
    public const string GetExpenseItemById = "GetExpenseItemById";

    /// <summary>
    /// Маршрут получения транзакции по идентификатору.
    /// </summary>
    public const string GetTransactionById = "GetTransactionById";
}
