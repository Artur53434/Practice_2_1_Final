namespace Finance.Application.Analytics.DTO;

/// <summary>
/// Результат аналитики за месяц: итоги по бюджету и фактическим тратам в разрезе категорий.
/// </summary>
/// <param name="Month">Месяц в формате <c>yyyy-MM</c>, за который построен отчёт.</param>
/// <param name="TotalBudget">Суммарный бюджет включённых в отчёт категорий в рублях.</param>
/// <param name="TotalActual">Суммарные фактические траты включённых в отчёт категорий в рублях.</param>
/// <param name="Categories">
/// Строки отчёта по категориям, у которых задан бюджет или есть фактические траты за месяц.
/// </param>
public sealed record MonthlyAnalyticsResponse(
    string Month,
    decimal TotalBudget,
    decimal TotalActual,
    IReadOnlyList<CategoryBudgetResponse> Categories);
