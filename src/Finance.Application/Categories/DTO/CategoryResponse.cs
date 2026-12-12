namespace Finance.Application.Categories.DTO;

/// <summary>
/// Представление категории расходов в ответах API.
/// </summary>
/// <param name="Id">Уникальный идентификатор категории.</param>
/// <param name="Name">Название категории.</param>
/// <param name="MonthlyBudget">Месячный бюджет категории в рублях.</param>
/// <param name="IsActive">Признак участия категории в текущем бюджетировании.</param>
public sealed record CategoryResponse(Guid Id, string Name, decimal MonthlyBudget, bool IsActive);
