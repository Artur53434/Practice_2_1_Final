using Finance.Application.Analytics.DTO;

namespace Finance.Application.Analytics;

/// <summary>
/// Сценарии аналитики: итог дня со «стикером» и сопоставление факта трат с месячным бюджетом.
/// </summary>
public interface IAnalyticsService
{
    /// <summary>
    /// Возвращает суммарные траты за день и стикер дня.
    /// </summary>
    /// <param name="date">Дата анализа; <c>null</c> — текущая дата.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Итог дня и стикер, рассчитанный по сумме всех транзакций дня.</returns>
    Task<DailyAnalyticsResponse> GetDailyAsync(DateOnly? date, CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает итоги месяца по категориям и их бюджетам.
    /// </summary>
    /// <param name="month">Месяц в формате <c>yyyy-MM</c>; <c>null</c> — текущий месяц.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Отчёт по категориям с признаком активности и остатком бюджета.</returns>
    /// <exception cref="Finance.Domain.Exceptions.ValidationException">Месяц указан в неверном формате.</exception>
    Task<MonthlyAnalyticsResponse> GetMonthlyAsync(string? month, CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает разбивку трат одного дня по категориям.
    /// </summary>
    /// <param name="date">Дата анализа; <c>null</c> — текущая дата.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>
    /// Итог дня и категории с тратами, отсортированные по убыванию суммы.
    /// Список категорий пуст, если за день трат не было.
    /// </returns>
    Task<CategoryBreakdownResponse> GetCategoryBreakdownAsync(DateOnly? date, CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает ряд трат по всем календарным дням месяца.
    /// </summary>
    /// <param name="month">Месяц в формате <c>yyyy-MM</c>; <c>null</c> — текущий месяц.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>По одной записи на каждый день месяца, включая дни без трат.</returns>
    /// <exception cref="Finance.Domain.Exceptions.ValidationException">Месяц указан в неверном формате.</exception>
    Task<DailySeriesResponse> GetDailySeriesAsync(string? month, CancellationToken cancellationToken);
}
