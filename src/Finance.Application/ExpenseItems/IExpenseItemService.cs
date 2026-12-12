using Finance.Application.ExpenseItems.DTO;

namespace Finance.Application.ExpenseItems;

/// <summary>
/// Сценарии работы со статьями расходов: чтение, создание, изменение и удаление.
/// </summary>
public interface IExpenseItemService
{
    /// <summary>
    /// Возвращает список статей расходов.
    /// </summary>
    /// <param name="categoryId">Фильтр по категории; <c>null</c> — все категории.</param>
    /// <param name="includeInactive">Включать ли неактивные статьи.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Статьи, отсортированные по названию категории и статьи.</returns>
    Task<IReadOnlyList<ExpenseItemResponse>> GetAllAsync(
        Guid? categoryId,
        bool includeInactive,
        CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает статью расходов по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор статьи.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>DTO статьи расходов.</returns>
    /// <exception cref="Finance.Domain.Exceptions.NotFoundException">Статья не найдена.</exception>
    Task<ExpenseItemResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Создаёт статью расходов.
    /// </summary>
    /// <param name="request">Данные новой статьи.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>DTO созданной статьи.</returns>
    /// <exception cref="Finance.Domain.Exceptions.ValidationException">Данные не прошли валидацию.</exception>
    /// <exception cref="Finance.Domain.Exceptions.NotFoundException">Категория не найдена.</exception>
    /// <exception cref="Finance.Domain.Exceptions.ConflictException">
    /// Статья с таким названием в категории уже существует.
    /// </exception>
    Task<ExpenseItemResponse> CreateAsync(CreateExpenseItemRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Изменяет статью расходов.
    /// </summary>
    /// <param name="id">Идентификатор изменяемой статьи.</param>
    /// <param name="request">Новые значения полей статьи.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>DTO обновлённой статьи.</returns>
    /// <exception cref="Finance.Domain.Exceptions.NotFoundException">Статья или категория не найдены.</exception>
    /// <exception cref="Finance.Domain.Exceptions.ValidationException">Данные не прошли валидацию.</exception>
    /// <exception cref="Finance.Domain.Exceptions.ConflictException">
    /// Статья с таким названием в категории уже существует.
    /// </exception>
    Task<ExpenseItemResponse> UpdateAsync(
        Guid id,
        UpdateExpenseItemRequest request,
        CancellationToken cancellationToken);

    /// <summary>
    /// Удаляет статью расходов.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой статьи.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача, завершающаяся после удаления.</returns>
    /// <exception cref="Finance.Domain.Exceptions.NotFoundException">Статья не найдена.</exception>
    /// <exception cref="Finance.Domain.Exceptions.ConflictException">У статьи есть транзакции.</exception>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
