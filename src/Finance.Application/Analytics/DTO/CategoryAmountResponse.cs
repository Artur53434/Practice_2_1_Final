namespace Finance.Application.Analytics.DTO;

/// <summary>
/// Фактические траты по одной категории за анализируемый период.
/// </summary>
/// <param name="CategoryId">Идентификатор категории.</param>
/// <param name="CategoryName">Текущее название категории.</param>
/// <param name="Amount">Сумма транзакций категории в рублях.</param>
public sealed record CategoryAmountResponse(Guid CategoryId, string CategoryName, decimal Amount);
