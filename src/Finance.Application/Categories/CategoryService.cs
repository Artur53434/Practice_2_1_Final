using Finance.Application.Abstractions;
using Finance.Application.Categories.DTO;
using Finance.Application.Categories.Mapping;
using Finance.Application.Common;
using Finance.Domain.Entities;
using Finance.Domain.Exceptions;
using FluentValidation;

namespace Finance.Application.Categories;

/// <summary>
/// Реализация сценариев работы с категориями расходов.
/// Содержит всю бизнес-логику категорий; контроллеры лишь вызывают эти методы.
/// </summary>
public sealed class CategoryService: ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateCategoryRequest> _createValidator;
    private readonly IValidator<UpdateCategoryRequest> _updateValidator;

    /// <summary>
    /// Инициализирует сервис категорий.
    /// </summary>
    /// <param name="categoryRepository">Репозиторий категорий.</param>
    /// <param name="unitOfWork">Единица работы для сохранения изменений.</param>
    /// <param name="createValidator">Валидатор запроса на создание категории.</param>
    /// <param name="updateValidator">Валидатор запроса на изменение категории.</param>
    /// <exception cref="ArgumentNullException">Любая из зависимостей не передана.</exception>
    public CategoryService(
        ICategoryRepository categoryRepository,
        IUnitOfWork unitOfWork,
        IValidator<CreateCategoryRequest> createValidator,
        IValidator<UpdateCategoryRequest> updateValidator)
    {
        ArgumentNullException.ThrowIfNull(categoryRepository);
        ArgumentNullException.ThrowIfNull(unitOfWork);
        ArgumentNullException.ThrowIfNull(createValidator);
        ArgumentNullException.ThrowIfNull(updateValidator);

        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    /// <summary>
    /// Возвращает список категорий.
    /// </summary>
    /// <param name="includeInactive">Включать ли неактивные категории.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Категории, отсортированные по названию.</returns>
    public async Task<IReadOnlyList<CategoryResponse>> GetAllAsync(
        bool includeInactive,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<Category> categories = await _categoryRepository.GetAllAsync(includeInactive, cancellationToken);

        return categories.Select(category => category.ToDto()).ToList();
    }

    /// <summary>
    /// Возвращает категорию по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор категории.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>DTO категории.</returns>
    /// <exception cref="NotFoundException">Категория не найдена.</exception>
    public async Task<CategoryResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        Category category = await GetRequiredAsync(id, cancellationToken);

        return category.ToDto();
    }

    /// <summary>
    /// Создаёт категорию расходов.
    /// </summary>
    /// <param name="request">Данные новой категории.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>DTO созданной категории.</returns>
    /// <exception cref="Finance.Domain.Exceptions.ValidationException">Данные не прошли валидацию.</exception>
    /// <exception cref="ConflictException">Категория с таким названием уже существует.</exception>
    public async Task<CategoryResponse> CreateAsync(
        CreateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        await _createValidator.EnsureValidAsync(request, cancellationToken);

        string name = request.Name.Trim();

        if (await _categoryRepository.ExistsWithNameAsync(name, null, cancellationToken))
        {
            throw new ConflictException($"Категория с названием «{name}» уже существует.");
        }

        var category = new Category(name, request.MonthlyBudget, request.IsActive);

        _categoryRepository.Add(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return category.ToDto();
    }

    /// <summary>
    /// Изменяет категорию расходов.
    /// </summary>
    /// <param name="id">Идентификатор изменяемой категории.</param>
    /// <param name="request">Новые значения полей категории.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>DTO обновлённой категории.</returns>
    /// <exception cref="NotFoundException">Категория не найдена.</exception>
    /// <exception cref="Finance.Domain.Exceptions.ValidationException">Данные не прошли валидацию.</exception>
    /// <exception cref="ConflictException">Категория с таким названием уже существует.</exception>
    public async Task<CategoryResponse> UpdateAsync(
        Guid id,
        UpdateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        await _updateValidator.EnsureValidAsync(request, cancellationToken);

        Category category = await GetRequiredAsync(id, cancellationToken);

        string name = request.Name.Trim();

        if (await _categoryRepository.ExistsWithNameAsync(name, id, cancellationToken))
        {
            throw new ConflictException($"Категория с названием «{name}» уже существует.");
        }

        category.Update(name, request.MonthlyBudget, request.IsActive);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return category.ToDto();
    }

    /// <summary>
    /// Удаляет категорию расходов.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой категории.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача, завершающаяся после удаления.</returns>
    /// <exception cref="NotFoundException">Категория не найдена.</exception>
    /// <exception cref="ConflictException">У категории есть статьи расходов.</exception>
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        Category category = await GetRequiredAsync(id, cancellationToken);

        if (await _categoryRepository.HasExpenseItemsAsync(id, cancellationToken))
        {
            throw new ConflictException(
                "Нельзя удалить категорию, у которой есть статьи расходов. "
                + "Сначала удалите статьи или перенесите их в другую категорию.");
        }

        _categoryRepository.Remove(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Загружает категорию или бросает исключение, если её нет.
    /// </summary>
    /// <param name="id">Идентификатор категории.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Найденная категория.</returns>
    /// <exception cref="NotFoundException">Категория не найдена.</exception>
    private async Task<Category> GetRequiredAsync(Guid id, CancellationToken cancellationToken)
    {
        Category? category = await _categoryRepository.GetByIdAsync(id, cancellationToken);

        return category ?? throw new NotFoundException("Категория", id);
    }
}
