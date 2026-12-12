using Finance.Domain.Constants;
using Finance.Domain.Enums;

namespace Finance.Domain.Services;

/// <summary>
/// Чистая функция расчёта «стикера» дня по суммарным тратам.
/// Вынесена в домен, чтобы границы порогов проверялись тестами отдельно
/// от слоя доступа к данным и не дублировались в аналитике.
/// </summary>
public static class DayStickerCalculator
{
    /// <summary>
    /// Определяет стикер дня по суммарной сумме трат.
    /// </summary>
    /// <param name="totalAmount">Суммарная сумма всех транзакций дня в рублях; должна быть неотрицательной.</param>
    /// <returns>
    /// <see cref="DaySticker.Green"/>, если сумма меньше <see cref="FinanceLimits.EconomicalDayThreshold"/>;
    /// <see cref="DaySticker.Yellow"/>, если сумма не превышает <see cref="FinanceLimits.NormalDayThreshold"/>;
    /// иначе <see cref="DaySticker.Red"/>.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Сумма отрицательна.</exception>
    public static DaySticker Calculate(decimal totalAmount)
    {
        if (totalAmount < 0m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(totalAmount),
                totalAmount,
                "Суммарная сумма трат за день не может быть отрицательной.");
        }

        if (totalAmount < FinanceLimits.EconomicalDayThreshold)
        {
            return DaySticker.Green;
        }

        if (totalAmount <= FinanceLimits.NormalDayThreshold)
        {
            return DaySticker.Yellow;
        }

        return DaySticker.Red;
    }
}
