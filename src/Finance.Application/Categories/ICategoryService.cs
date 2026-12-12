using Finance.Application.Categories.DTO;

namespace Finance.Application.Categories;

/// <summary>
/// Сценарии работы с категориями расходов: чтение, создание, изменение и удаление.
/// </summary>
public interface ICategoryService
{
    /// <summary>
    /// Возвращает список категорий.
    /// </summary>
    /// <param name="includeInactive">Включать ли неактивные категории.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Категории, отсортированные по названию.</returns>
    Task<IReadOnlyList<CategoryResponse>> GetAllAsync(bool includeInactive, CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает категорию по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор категории.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>DTO категории.</returns>
    /// <exception cref="Finance.Domain.Exceptions.NotFoundException">Категория не найдена.</exception>
    Task<CategoryResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Создаёт категорию расходов.
    /// </summary>
    /// <param name="request">Данные новой категории.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>DTO созданной категории.</returns>
    /// <exception cref="Finance.Domain.Exceptions.ValidationException">Данные не прошли валидацию.</exception>
    /// <exception cref="Finance.Domain.Exceptions.ConflictException">
    /// Категория с таким названием уже существует.
    /// </exception>
    Task<CategoryResponse> CreateAsync(CreateCategoryRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Изменяет категорию расходов.
    /// </summary>
    /// <param name="id">Идентификатор изменяемой категории.</param>
    /// <param name="request">Новые значения полей категории.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>DTO обновлённой категории.</returns>
    /// <exception cref="Finance.Domain.Exceptions.NotFoundException">Категория не найдена.</exception>
    /// <exception cref="Finance.Domain.Exceptions.ValidationException">Данные не прошли валидацию.</exception>
    /// <exception cref="Finance.Domain.Exceptions.ConflictException">
    /// Категория с таким названием уже существует.
    /// </exception>
    Task<CategoryResponse> UpdateAsync(Guid id, UpdateCategoryRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Удаляет категорию расходов.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой категории.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача, завершающаяся после удаления.</returns>
    /// <exception cref="Finance.Domain.Exceptions.NotFoundException">Категория не найдена.</exception>
    /// <exception cref="Finance.Domain.Exceptions.ConflictException">У категории есть статьи расходов.</exception>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
