using Finance.Domain.Entities;

namespace Finance.Application.Abstractions;

/// <summary>
/// Доступ к категориям расходов. Реализация работает через Entity Framework Core.
/// </summary>
public interface ICategoryRepository
{
    /// <summary>
    /// Возвращает список категорий.
    /// </summary>
    /// <param name="includeInactive">Включать ли неактивные категории.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Категории, отсортированные по названию.</returns>
    Task<IReadOnlyList<Category>> GetAllAsync(bool includeInactive, CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает категорию по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор категории.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Категория либо <c>null</c>, если запись не найдена.</returns>
    Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Проверяет, существует ли категория с таким названием (без учёта регистра).
    /// </summary>
    /// <param name="name">Проверяемое название.</param>
    /// <param name="excludeId">Идентификатор категории, которую нужно исключить из проверки (обновление).</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns><c>true</c>, если категория с таким названием уже есть.</returns>
    Task<bool> ExistsWithNameAsync(string name, Guid? excludeId, CancellationToken cancellationToken);

    /// <summary>
    /// Проверяет, есть ли у категории статьи расходов.
    /// </summary>
    /// <param name="categoryId">Идентификатор категории.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns><c>true</c>, если у категории есть хотя бы одна статья.</returns>
    Task<bool> HasExpenseItemsAsync(Guid categoryId, CancellationToken cancellationToken);

    /// <summary>
    /// Добавляет категорию в контекст данных.
    /// </summary>
    /// <param name="category">Созданная категория.</param>
    void Add(Category category);

    /// <summary>
    /// Помечает категорию на удаление.
    /// </summary>
    /// <param name="category">Удаляемая категория.</param>
    void Remove(Category category);
}
