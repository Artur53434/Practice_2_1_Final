namespace Finance.Application.ExpenseItems.DTO;

/// <summary>
/// Представление статьи расходов в ответах API.
/// </summary>
/// <param name="Id">Уникальный идентификатор статьи.</param>
/// <param name="Name">Название статьи.</param>
/// <param name="CategoryId">Идентификатор категории статьи.</param>
/// <param name="CategoryName">Название категории для удобства клиента.</param>
/// <param name="IsActive">Признак активности статьи.</param>
public sealed record ExpenseItemResponse(
    Guid Id,
    string Name,
    Guid CategoryId,
    string CategoryName,
    bool IsActive);
