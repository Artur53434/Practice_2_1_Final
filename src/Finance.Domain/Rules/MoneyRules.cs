using Finance.Domain.Constants;

namespace Finance.Domain.Rules;

/// <summary>
/// Общие правила проверки денежных сумм предметной области.
/// </summary>
public static class MoneyRules
{
    /// <summary>
    /// Проверяет, что сумма содержит не более <see cref="FinanceLimits.MoneyScale"/> знаков после запятой.
    /// </summary>
    /// <param name="amount">Проверяемая сумма в рублях.</param>
    /// <returns><see langword="true"/>, если сумма представима в денежном масштабе.</returns>
    public static bool HasMoneyScale(decimal amount)
    {
        return decimal.Round(amount, FinanceLimits.MoneyScale) == amount;
    }
}
