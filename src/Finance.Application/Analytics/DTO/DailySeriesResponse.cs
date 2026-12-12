namespace Finance.Application.Analytics.DTO;

/// <summary>
/// Ряд трат по всем календарным дням одного месяца.
/// </summary>
/// <param name="Month">Месяц в формате <c>yyyy-MM</c>.</param>
/// <param name="TotalAmount">Сумма всех дней месяца в рублях.</param>
/// <param name="Days">
/// По одной записи на каждый календарный день месяца, включая дни без трат,
/// в порядке возрастания даты.
/// </param>
public sealed record DailySeriesResponse(
    string Month,
    decimal TotalAmount,
    IReadOnlyList<DayAmountResponse> Days);
