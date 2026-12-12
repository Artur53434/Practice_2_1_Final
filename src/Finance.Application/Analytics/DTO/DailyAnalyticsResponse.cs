using Finance.Domain.Enums;

namespace Finance.Application.Analytics.DTO;

/// <summary>
/// Результат аналитики за конкретный день: суммарные траты и визуальный «стикер» дня.
/// </summary>
/// <param name="Date">Дата, за которую рассчитаны траты.</param>
/// <param name="TotalAmount">Суммарная сумма всех транзакций дня в рублях.</param>
/// <param name="Sticker">
/// Стикер дня: <see cref="DaySticker.Green"/> при сумме меньше 500 ₽,
/// <see cref="DaySticker.Yellow"/> при сумме от 500 до 2000 ₽ включительно,
/// <see cref="DaySticker.Red"/> при сумме больше 2000 ₽.
/// </param>
public sealed record DailyAnalyticsResponse(DateOnly Date, decimal TotalAmount, DaySticker Sticker);
