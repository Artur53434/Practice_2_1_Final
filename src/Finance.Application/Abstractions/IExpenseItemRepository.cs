using Finance.Domain.Entities;

namespace Finance.Application.Abstractions;

/// <summary>
/// Доступ к статьям расходов. Реализация работает через Entity Framework Core.
/// </summary>
public interface IExpenseItemRepository
{
    /// <summary>
    /// Возвращает список статей расходов.
    /// </summary>
    /// <param name="categoryId">Фильтр по категории; <c>null</c> — все категории.</param>
    /// <param name="includeInactive">Включать ли неактивные статьи.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Статьи с загруженной категорией, отсортированные по названию.</returns>
    Task<IReadOnlyList<ExpenseItem>> GetAllAsync(Guid? categoryId, bool includeInactive, CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает статью расходов по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор статьи.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Статья с загруженной категорией либо <c>null</c>, если запись не найдена.</returns>
    Task<ExpenseItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Проверяет, существует ли статья с таким названием внутри категории (без учёта регистра).
    /// </summary>
    /// <param name="name">Проверяемое название.</param>
    /// <param name="categoryId">Идентификатор категории.</param>
    /// <param name="excludeId">Идентификатор статьи, которую нужно исключить из проверки (обновление).</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns><c>true</c>, если статья с таким названием в категории уже есть.</returns>
    Task<bool> ExistsWithNameAsync(string name, Guid categoryId, Guid? excludeId, CancellationToken cancellationToken);

    /// <summary>
    /// Проверяет, есть ли у статьи транзакции.
    /// </summary>
    /// <param name="expenseItemId">Идентификатор статьи.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns><c>true</c>, если у статьи есть хотя бы одна транзакция.</returns>
    Task<bool> HasTransactionsAsync(Guid expenseItemId, CancellationToken cancellationToken);

    /// <summary>
    /// Добавляет статью расходов в контекст данных.
    /// </summary>
    /// <param name="expenseItem">Созданная статья.</param>
    void Add(ExpenseItem expenseItem);

    /// <summary>
    /// Помечает статью расходов на удаление.
    /// </summary>
    /// <param name="expenseItem">Удаляемая статья.</param>
    void Remove(ExpenseItem expenseItem);
}
