using Finance.Application.Abstractions;
using Finance.Application.Analytics;

namespace Finance.UnitTests.Fakes;

/// <summary>
/// Управляемая заглушка репозитория аналитики: возвращает заранее заданные строки отчётов
/// и запоминает границы запрошенного периода.
/// </summary>
public sealed class FakeAnalyticsRepository: IAnalyticsRepository
{
    /// <summary>
    /// Строки отчёта по категориям, которые вернёт репозиторий.
    /// </summary>
    public List<CategoryPeriodTotal> CategoryTotals { get; } = [];

    /// <summary>
    /// Суммы по дням, которые вернёт репозиторий (дни без трат сюда не попадают).
    /// </summary>
    public List<DayAmountTotal> DailyTotals { get; } = [];

    /// <summary>
    /// Первая дата последнего запроса отчёта по категориям.
    /// </summary>
    public DateOnly? LastCategoryFrom { get; private set; }

    /// <summary>
    /// Последняя дата последнего запроса отчёта по категориям.
    /// </summary>
    public DateOnly? LastCategoryTo { get; private set; }

    /// <summary>
    /// Первая дата последнего запроса сумм по дням.
    /// </summary>
    public DateOnly? LastDailyFrom { get; private set; }

    /// <summary>
    /// Последняя дата последнего запроса сумм по дням.
    /// </summary>
    public DateOnly? LastDailyTo { get; private set; }

    /// <summary>
    /// Возвращает заданные строки отчёта по категориям.
    /// </summary>
    /// <param name="fromDate">Первая дата периода включительно.</param>
    /// <param name="toDate">Последняя дата периода включительно.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Заданные строки отчёта.</returns>
    public Task<IReadOnlyList<CategoryPeriodTotal>> GetCategoryTotalsAsync(
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken)
    {
        LastCategoryFrom = fromDate;
        LastCategoryTo = toDate;

        return Task.FromResult<IReadOnlyList<CategoryPeriodTotal>>(CategoryTotals);
    }

    /// <summary>
    /// Возвращает заданные суммы по дням.
    /// </summary>
    /// <param name="fromDate">Первая дата периода включительно.</param>
    /// <param name="toDate">Последняя дата периода включительно.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Заданные суммы по дням.</returns>
    public Task<IReadOnlyList<DayAmountTotal>> GetDailyTotalsAsync(
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken)
    {
        LastDailyFrom = fromDate;
        LastDailyTo = toDate;

        return Task.FromResult<IReadOnlyList<DayAmountTotal>>(DailyTotals);
    }
}
