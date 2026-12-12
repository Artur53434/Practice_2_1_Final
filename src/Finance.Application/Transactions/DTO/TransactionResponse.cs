namespace Finance.Application.Transactions.DTO;

/// <summary>
/// Представление транзакции расхода в ответах API.
/// </summary>
/// <param name="Id">Уникальный идентификатор транзакции.</param>
/// <param name="Date">Дата транзакции без времени.</param>
/// <param name="Amount">Сумма расхода в рублях.</param>
/// <param name="Comment">Комментарий к транзакции; <c>null</c>, если не задан.</param>
/// <param name="ExpenseItemId">Идентификатор статьи расхода.</param>
/// <param name="ExpenseItemName">Название статьи расхода.</param>
/// <param name="CategoryId">Идентификатор категории статьи.</param>
/// <param name="CategoryName">Название категории статьи.</param>
public sealed record TransactionResponse(
    Guid Id,
    DateOnly Date,
    decimal Amount,
    string? Comment,
    Guid ExpenseItemId,
    string ExpenseItemName,
    Guid CategoryId,
    string CategoryName);
