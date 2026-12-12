using Finance.Application.Transactions.DTO;
using Finance.Domain.Entities;

namespace Finance.Application.Transactions.Mapping;

/// <summary>
/// Явный маппинг транзакции в DTO ответа. AutoMapper не используется по требованию ТЗ.
/// </summary>
public static class TransactionMapping
{
    /// <summary>
    /// Преобразует сущность транзакции в DTO ответа, используя загруженные статью и категорию.
    /// </summary>
    /// <param name="transaction">Сущность транзакции с загруженными навигационными свойствами.</param>
    /// <returns>DTO транзакции.</returns>
    /// <exception cref="ArgumentNullException">Сущность не передана.</exception>
    public static TransactionResponse ToDto(this Transaction transaction)
    {
        ArgumentNullException.ThrowIfNull(transaction);

        // Статья всегда указана (обязательный внешний ключ), но навигация может быть не загружена,
        // поэтому идентификатор категории берётся через безопасную навигацию.
        Guid categoryId = transaction.ExpenseItem?.CategoryId ?? Guid.Empty;

        return new TransactionResponse(
            transaction.Id,
            transaction.Date,
            transaction.Amount,
            transaction.Comment,
            transaction.ExpenseItemId,
            transaction.ExpenseItem?.Name ?? string.Empty,
            categoryId,
            transaction.ExpenseItem?.Category?.Name ?? string.Empty);
    }

    /// <summary>
    /// Преобразует транзакцию в DTO с явно переданной статьёй расхода.
    /// Используется при создании и изменении, когда навигационные свойства ещё не загружены.
    /// </summary>
    /// <param name="transaction">Сущность транзакции.</param>
    /// <param name="expenseItem">Статья расхода с загруженной категорией.</param>
    /// <returns>DTO транзакции.</returns>
    /// <exception cref="ArgumentNullException">Транзакция или статья не переданы.</exception>
    public static TransactionResponse ToDto(this Transaction transaction, ExpenseItem expenseItem)
    {
        ArgumentNullException.ThrowIfNull(transaction);
        ArgumentNullException.ThrowIfNull(expenseItem);

        return new TransactionResponse(
            transaction.Id,
            transaction.Date,
            transaction.Amount,
            transaction.Comment,
            expenseItem.Id,
            expenseItem.Name,
            expenseItem.CategoryId,
            expenseItem.Category?.Name ?? string.Empty);
    }
}
