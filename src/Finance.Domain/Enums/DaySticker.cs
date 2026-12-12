namespace Finance.Domain.Enums;

/// <summary>
/// Визуальный «стикер» дня, характеризующий суммарные траты за выбранную дату.
/// Соответствие порогам задано в <see cref="Finance.Domain.Constants.FinanceLimits"/>:
/// <c>&lt; 500 ₽</c> — <see cref="Green"/>,
/// <c>500…2000 ₽</c> включительно — <see cref="Yellow"/>,
/// <c>&gt; 2000 ₽</c> — <see cref="Red"/>.
/// </summary>
public enum DaySticker
{
    /// <summary>
    /// Зелёный стикер: день прошёл экономно, суммарные траты меньше 500 ₽.
    /// </summary>
    Green = 0,

    /// <summary>
    /// Жёлтый стикер: траты в пределах обычного, суммарно от 500 до 2000 ₽ включительно.
    /// </summary>
    Yellow = 1,

    /// <summary>
    /// Красный стикер: день был затратным, суммарные траты больше 2000 ₽.
    /// </summary>
    Red = 2,
}
