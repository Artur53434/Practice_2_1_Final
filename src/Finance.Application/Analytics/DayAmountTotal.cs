namespace Finance.Application.Analytics;

/// <summary>
/// Суммарные траты за один календарный день.
/// </summary>
/// <param name="Date">Календарный день, к которому относится сумма.</param>
/// <param name="Amount">Сумма всех транзакций этого дня в рублях.</param>
public sealed record DayAmountTotal(DateOnly Date, decimal Amount);
