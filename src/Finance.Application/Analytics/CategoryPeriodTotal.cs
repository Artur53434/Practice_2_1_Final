namespace Finance.Application.Analytics;

/// <summary>
/// Строка отчёта «факт против бюджета» по одной категории за период.
/// </summary>
/// <param name="CategoryId">Идентификатор категории.</param>
/// <param name="CategoryName">Название категории.</param>
/// <param name="MonthlyBudget">Месячный бюджет категории в рублях.</param>
/// <param name="IsActive">Признак участия категории в текущем бюджетировании.</param>
/// <param name="ActualTotal">Фактическая сумма трат по категории за период в рублях.</param>
public sealed record CategoryPeriodTotal(
    Guid CategoryId,
    string CategoryName,
    decimal MonthlyBudget,
    bool IsActive,
    decimal ActualTotal);
