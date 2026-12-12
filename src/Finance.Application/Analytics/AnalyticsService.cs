using System.Globalization;
using Finance.Application.Abstractions;
using Finance.Application.Analytics.DTO;
using Finance.Application.Common;
using Finance.Domain.Enums;
using Finance.Domain.Services;

namespace Finance.Application.Analytics;

/// <summary>
/// Реализация сценариев аналитики: итог дня со стикером и отчёт «факт против бюджета» за месяц.
/// </summary>
public sealed class AnalyticsService: IAnalyticsService
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly IAnalyticsRepository _analyticsRepository;

    /// <summary>
    /// Инициализирует сервис аналитики.
    /// </summary>
    /// <param name="transactionRepository">Репозиторий транзакций для подсчёта итога дня.</param>
    /// <param name="analyticsRepository">Репозиторий агрегированных данных по категориям.</param>
    /// <exception cref="ArgumentNullException">Любая из зависимостей не передана.</exception>
    public AnalyticsService(
        ITransactionRepository transactionRepository,
        IAnalyticsRepository analyticsRepository)
    {
        ArgumentNullException.ThrowIfNull(transactionRepository);
        ArgumentNullException.ThrowIfNull(analyticsRepository);

        _transactionRepository = transactionRepository;
        _analyticsRepository = analyticsRepository;
    }

    /// <summary>
    /// Возвращает суммарные траты за день и стикер дня.
    /// </summary>
    /// <param name="date">Дата анализа; <c>null</c> — текущая дата.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Итог дня и стикер, рассчитанный по сумме всех транзакций дня.</returns>
    public async Task<DailyAnalyticsResponse> GetDailyAsync(DateOnly? date, CancellationToken cancellationToken)
    {
        DateOnly targetDate = ResolveDate(date);

        // Стикер считается по всем транзакциям дня, включая транзакции по неактивным статьям:
        // это осознанное решение, зафиксированное в README.
        decimal totalAmount = await _transactionRepository.GetDailyTotalAsync(targetDate, null, cancellationToken);
        DaySticker sticker = DayStickerCalculator.Calculate(totalAmount);

        return new DailyAnalyticsResponse(targetDate, totalAmount, sticker);
    }

    /// <summary>
    /// Возвращает итоги месяца по категориям и их бюджетам.
    /// </summary>
    /// <param name="month">Месяц в формате <c>yyyy-MM</c>; <c>null</c> — текущий месяц.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Отчёт по категориям с признаком активности и остатком бюджета.</returns>
    /// <exception cref="Finance.Domain.Exceptions.ValidationException">Месяц указан в неверном формате.</exception>
    public async Task<MonthlyAnalyticsResponse> GetMonthlyAsync(string? month, CancellationToken cancellationToken)
    {
        DateOnly monthStart = ResolveMonthStart(month);
        DateOnly monthEnd = PeriodParser.GetMonthEnd(monthStart);

        IReadOnlyList<CategoryPeriodTotal> totals = await _analyticsRepository.GetCategoryTotalsAsync(
            monthStart,
            monthEnd,
            cancellationToken);

        // В отчёт попадают категории, у которых задан бюджет или есть фактические траты за месяц;
        // полностью «пустые» категории не засоряют ответ.
        var categories = totals
            .Where(total => total.MonthlyBudget > 0m || total.ActualTotal > 0m)
            .Select(total => new CategoryBudgetResponse(
                total.CategoryId,
                total.CategoryName,
                total.MonthlyBudget,
                total.ActualTotal,
                total.IsActive,
                total.MonthlyBudget - total.ActualTotal))
            .ToList();

        decimal totalBudget = categories.Sum(category => category.MonthlyBudget);
        decimal totalActual = categories.Sum(category => category.ActualTotal);
        string monthLabel = monthStart.ToString(PeriodParser.MonthFormat, CultureInfo.InvariantCulture);

        return new MonthlyAnalyticsResponse(monthLabel, totalBudget, totalActual, categories);
    }

    /// <summary>
    /// Возвращает разбивку трат одного дня по категориям.
    /// </summary>
    /// <param name="date">Дата анализа; <c>null</c> — текущая дата.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>
    /// Итог дня и категории с тратами, отсортированные по убыванию суммы.
    /// Список категорий пуст, если за день трат не было.
    /// </returns>
    public async Task<CategoryBreakdownResponse> GetCategoryBreakdownAsync(
        DateOnly? date,
        CancellationToken cancellationToken)
    {
        DateOnly targetDate = ResolveDate(date);

        IReadOnlyList<CategoryPeriodTotal> totals = await _analyticsRepository.GetCategoryTotalsAsync(
            targetDate,
            targetDate,
            cancellationToken);

        // В разбивку попадают только категории с тратами: нулевые строки в диаграмме бесполезны.
        // Сортировка выполняется в памяти: ORDER BY по decimal в SQLite уходит в collation EF_DECIMAL.
        var categories = totals
            .Where(total => total.ActualTotal > 0m)
            .Select(total => new CategoryAmountResponse(total.CategoryId, total.CategoryName, total.ActualTotal))
            .OrderByDescending(category => category.Amount)
            .ThenBy(category => category.CategoryName, StringComparer.Ordinal)
            .ToList();

        decimal totalAmount = categories.Sum(category => category.Amount);

        return new CategoryBreakdownResponse(targetDate, totalAmount, categories);
    }

    /// <summary>
    /// Возвращает ряд трат по всем календарным дням месяца.
    /// </summary>
    /// <param name="month">Месяц в формате <c>yyyy-MM</c>; <c>null</c> — текущий месяц.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>По одной записи на каждый день месяца, включая дни без трат.</returns>
    /// <exception cref="Finance.Domain.Exceptions.ValidationException">Месяц указан в неверном формате.</exception>
    public async Task<DailySeriesResponse> GetDailySeriesAsync(string? month, CancellationToken cancellationToken)
    {
        DateOnly monthStart = ResolveMonthStart(month);
        DateOnly monthEnd = PeriodParser.GetMonthEnd(monthStart);

        IReadOnlyList<DayAmountTotal> totals = await _analyticsRepository.GetDailyTotalsAsync(
            monthStart,
            monthEnd,
            cancellationToken);

        var amountByDate = totals.ToDictionary(total => total.Date, total => total.Amount);

        // Дни без трат достраиваются нулями: иначе ось графика «схлопывается» и пропуски незаметны.
        var days = new List<DayAmountResponse>(DateTime.DaysInMonth(monthStart.Year, monthStart.Month));

        for (DateOnly cursor = monthStart; cursor <= monthEnd; cursor = cursor.AddDays(1))
        {
            decimal amount = amountByDate.TryGetValue(cursor, out decimal stored) ? stored : 0m;
            days.Add(new DayAmountResponse(cursor, amount, DayStickerCalculator.Calculate(amount)));
        }

        decimal totalAmount = days.Sum(day => day.Amount);
        string monthLabel = monthStart.ToString(PeriodParser.MonthFormat, CultureInfo.InvariantCulture);

        return new DailySeriesResponse(monthLabel, totalAmount, days);
    }

    /// <summary>
    /// Подставляет текущую дату, если дата в запросе не задана.
    /// </summary>
    /// <param name="date">Дата из запроса или <c>null</c>.</param>
    /// <returns>Дата запроса либо текущая дата.</returns>
    private static DateOnly ResolveDate(DateOnly? date)
    {
        return date ?? DateOnly.FromDateTime(DateTime.Now);
    }

    /// <summary>
    /// Определяет первый день месяца запроса либо текущего месяца.
    /// </summary>
    /// <param name="month">Месяц в формате <c>yyyy-MM</c> или <c>null</c>.</param>
    /// <returns>Первая дата выбранного месяца.</returns>
    private static DateOnly ResolveMonthStart(string? month)
    {
        return string.IsNullOrWhiteSpace(month)
            ? PeriodParser.GetMonthStart(DateOnly.FromDateTime(DateTime.Now))
            : PeriodParser.ParseMonthStart(month);
    }
}
