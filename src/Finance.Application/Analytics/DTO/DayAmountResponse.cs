using Finance.Domain.Enums;

namespace Finance.Application.Analytics.DTO;

/// <summary>
/// Траты за один календарный день внутри ряда по месяца.
/// </summary>
/// <param name="Date">Календарный день.</param>
/// <param name="Amount">Сумма транзакций дня; <c>0</c> для дней без трат.</param>
/// <param name="Sticker">Стикер дня, рассчитанный по порогам <c>500</c> и <c>2000</c> ₽.</param>
public sealed record DayAmountResponse(DateOnly Date, decimal Amount, DaySticker Sticker);
