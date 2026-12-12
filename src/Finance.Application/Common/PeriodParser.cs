using Finance.Domain.Exceptions;

namespace Finance.Application.Common;

/// <summary>
/// Разбор строкового представления периода и вычисление границ месяца.
/// Единый формат месяца для API — <c>yyyy-MM</c>; формат даты — <c>yyyy-MM-dd</c>.
/// </summary>
public static class PeriodParser
{
    /// <summary>
    /// Формат строкового представления месяца в API.
    /// </summary>
    public const string MonthFormat = "yyyy-MM";

    /// <summary>
    /// Формат строкового представления даты в API.
    /// </summary>
    public const string DateFormat = "yyyy-MM-dd";

    /// <summary>
    /// Разбирает строку месяца <c>yyyy-MM</c> и возвращает его первый день.
    /// </summary>
    /// <param name="month">Строка месяца в формате <c>yyyy-MM</c>.</param>
    /// <returns>Первая дата месяца.</returns>
    /// <exception cref="ValidationException">Строка пуста или не соответствует формату.</exception>
    public static DateOnly ParseMonthStart(string month)
    {
        if (string.IsNullOrWhiteSpace(month))
        {
            throw ValidationException.ForField(
                "month",
                $"Параметр month обязателен и должен быть в формате {MonthFormat}.");
        }

        if (!DateOnly.TryParseExact(
                $"{month.Trim()}-01",
                DateFormat,
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out DateOnly monthStart))
        {
            throw ValidationException.ForField(
                "month",
                $"Параметр month должен быть в формате {MonthFormat}, например 2026-12.");
        }

        return monthStart;
    }

    /// <summary>
    /// Возвращает последний день месяца по его первому дню.
    /// </summary>
    /// <param name="monthStart">Первая дата месяца.</param>
    /// <returns>Последняя дата того же месяца.</returns>
    public static DateOnly GetMonthEnd(DateOnly monthStart)
    {
        return monthStart.AddMonths(1).AddDays(-1);
    }

    /// <summary>
    /// Возвращает первый день месяца, в который попадает указанная дата.
    /// </summary>
    /// <param name="date">Любая дата месяца.</param>
    /// <returns>Первая дата месяца, содержащего <paramref name="date"/>.</returns>
    public static DateOnly GetMonthStart(DateOnly date)
    {
        return new DateOnly(date.Year, date.Month, 1);
    }
}
