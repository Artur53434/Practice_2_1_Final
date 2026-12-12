namespace Finance.Application.Analytics.DTO;

/// <summary>
/// Строка отчёта «факт против бюджета» по одной категории за месяц.
/// </summary>
/// <param name="CategoryId">Идентификатор категории.</param>
/// <param name="CategoryName">Название категории.</param>
/// <param name="MonthlyBudget">Месячный бюджет категории в рублях.</param>
/// <param name="ActualTotal">Фактическая сумма трат по категории за месяц в рублях.</param>
/// <param name="IsActive">Признак участия категории в текущем бюджетировании.</param>
/// <param name="Remaining">Остаток бюджета: бюджет минус факт (может быть отрицательным при перерасходе).</param>
public sealed record CategoryBudgetResponse(
    Guid CategoryId,
    string CategoryName,
    decimal MonthlyBudget,
    decimal ActualTotal,
    bool IsActive,
    decimal Remaining);
