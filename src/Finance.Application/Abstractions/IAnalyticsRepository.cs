using Finance.Application.Analytics;

namespace Finance.Application.Abstractions;

/// <summary>
/// Доступ к агрегированным данным для аналитики. Реализация работает через Entity Framework Core.
/// </summary>
public interface IAnalyticsRepository
{
    /// <summary>
    /// Возвращает фактические траты по категориям за период вместе с их месячными бюджетами.
    /// </summary>
    /// <param name="fromDate">Первая дата периода включительно.</param>
    /// <param name="toDate">Последняя дата периода включительно.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Строки отчёта по всем категориям; категории без трат имеют нулевой факт.</returns>
    Task<IReadOnlyList<CategoryPeriodTotal>> GetCategoryTotalsAsync(
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает суммарные траты по дням за период.
    /// </summary>
    /// <param name="fromDate">Первая дата периода включительно.</param>
    /// <param name="toDate">Последняя дата периода включительно.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>
    /// По одной записи на каждый день, в который были транзакции; дни без трат отсутствуют.
    /// Записи отсортированы по возрастанию даты.
    /// </returns>
    Task<IReadOnlyList<DayAmountTotal>> GetDailyTotalsAsync(
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken);
}
