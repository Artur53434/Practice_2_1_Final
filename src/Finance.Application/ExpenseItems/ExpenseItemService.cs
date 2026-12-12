using Finance.Application.Abstractions;
using Finance.Application.Common;
using Finance.Application.ExpenseItems.DTO;
using Finance.Application.ExpenseItems.Mapping;
using Finance.Domain.Entities;
using Finance.Domain.Exceptions;
using FluentValidation;

namespace Finance.Application.ExpenseItems;

/// <summary>
/// Реализация сценариев работы со статьями расходов.
/// Содержит бизнес-логику статей; контроллеры лишь вызывают эти методы.
/// </summary>
public sealed class ExpenseItemService: IExpenseItemService
{
    private readonly IExpenseItemRepository _expenseItemRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateExpenseItemRequest> _createValidator;
    private readonly IValidator<UpdateExpenseItemRequest> _updateValidator;

    /// <summary>
    /// Инициализирует сервис статей расходов.
    /// </summary>
    /// <param name="expenseItemRepository">Репозиторий статей расходов.</param>
    /// <param name="categoryRepository">Репозиторий категорий, нужен для проверки существования категории.</param>
    /// <param name="unitOfWork">Единица работы для сохранения изменений.</param>
    /// <param name="createValidator">Валидатор запроса на создание статьи.</param>
    /// <param name="updateValidator">Валидатор запроса на изменение статьи.</param>
    /// <exception cref="ArgumentNullException">Любая из зависимостей не передана.</exception>
    public ExpenseItemService(
        IExpenseItemRepository expenseItemRepository,
        ICategoryRepository categoryRepository,
        IUnitOfWork unitOfWork,
        IValidator<CreateExpenseItemRequest> createValidator,
        IValidator<UpdateExpenseItemRequest> updateValidator)
    {
        ArgumentNullException.ThrowIfNull(expenseItemRepository);
        ArgumentNullException.ThrowIfNull(categoryRepository);
        ArgumentNullException.ThrowIfNull(unitOfWork);
        ArgumentNullException.ThrowIfNull(createValidator);
        ArgumentNullException.ThrowIfNull(updateValidator);

        _expenseItemRepository = expenseItemRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    /// <summary>
    /// Возвращает список статей расходов.
    /// </summary>
    /// <param name="categoryId">Фильтр по категории; <c>null</c> — все категории.</param>
    /// <param name="includeInactive">Включать ли неактивные статьи.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Статьи, отсортированные по названию категории и статьи.</returns>
    public async Task<IReadOnlyList<ExpenseItemResponse>> GetAllAsync(
        Guid? categoryId,
        bool includeInactive,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<ExpenseItem> expenseItems = await _expenseItemRepository
            .GetAllAsync(categoryId, includeInactive, cancellationToken);

        return expenseItems.Select(expenseItem => expenseItem.ToDto()).ToList();
    }

    /// <summary>
    /// Возвращает статью расходов по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор статьи.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>DTO статьи расходов.</returns>
    /// <exception cref="NotFoundException">Статья не найдена.</exception>
    public async Task<ExpenseItemResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        ExpenseItem expenseItem = await GetRequiredAsync(id, cancellationToken);

        return expenseItem.ToDto();
    }

    /// <summary>
    /// Создаёт статью расходов.
    /// </summary>
    /// <param name="request">Данные новой статьи.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>DTO созданной статьи.</returns>
    /// <exception cref="Finance.Domain.Exceptions.ValidationException">Данные не прошли валидацию.</exception>
    /// <exception cref="NotFoundException">Категория не найдена.</exception>
    /// <exception cref="ConflictException">Статья с таким названием в категории уже существует.</exception>
    public async Task<ExpenseItemResponse> CreateAsync(
        CreateExpenseItemRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        await _createValidator.EnsureValidAsync(request, cancellationToken);

        Category category = await GetCategoryAsync(request.CategoryId, cancellationToken);

        string name = request.Name.Trim();

        if (await _expenseItemRepository.ExistsWithNameAsync(name, category.Id, null, cancellationToken))
        {
            throw new ConflictException(
                $"В категории «{category.Name}» уже есть статья с названием «{name}».");
        }

        var expenseItem = new ExpenseItem(name, category.Id, request.IsActive);

        _expenseItemRepository.Add(expenseItem);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return expenseItem.ToDto(category.Name);
    }

    /// <summary>
    /// Изменяет статью расходов.
    /// </summary>
    /// <param name="id">Идентификатор изменяемой статьи.</param>
    /// <param name="request">Новые значения полей статьи.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>DTO обновлённой статьи.</returns>
    /// <exception cref="NotFoundException">Статья или категория не найдены.</exception>
    /// <exception cref="Finance.Domain.Exceptions.ValidationException">Данные не прошли валидацию.</exception>
    /// <exception cref="ConflictException">Статья с таким названием в категории уже существует.</exception>
    public async Task<ExpenseItemResponse> UpdateAsync(
        Guid id,
        UpdateExpenseItemRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        await _updateValidator.EnsureValidAsync(request, cancellationToken);

        ExpenseItem expenseItem = await GetRequiredAsync(id, cancellationToken);
        Category category = await GetCategoryAsync(request.CategoryId, cancellationToken);

        string name = request.Name.Trim();

        if (await _expenseItemRepository.ExistsWithNameAsync(
                name,
                category.Id,
                id,
                cancellationToken))
        {
            throw new ConflictException(
                $"В категории «{category.Name}» уже есть статья с названием «{name}».");
        }

        expenseItem.Update(name, category.Id, request.IsActive);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return expenseItem.ToDto(category.Name);
    }

    /// <summary>
    /// Удаляет статью расходов.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой статьи.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача, завершающаяся после удаления.</returns>
    /// <exception cref="NotFoundException">Статья не найдена.</exception>
    /// <exception cref="ConflictException">У статьи есть транзакции.</exception>
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        ExpenseItem expenseItem = await GetRequiredAsync(id, cancellationToken);

        if (await _expenseItemRepository.HasTransactionsAsync(id, cancellationToken))
        {
            throw new ConflictException(
                "Нельзя удалить статью расхода, у которой есть транзакции. "
                + "Удалите транзакции или деактивируйте статью.");
        }

        _expenseItemRepository.Remove(expenseItem);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Загружает статью расходов или бросает исключение, если её нет.
    /// </summary>
    /// <param name="id">Идентификатор статьи.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Найденная статья.</returns>
    /// <exception cref="NotFoundException">Статья не найдена.</exception>
    private async Task<ExpenseItem> GetRequiredAsync(Guid id, CancellationToken cancellationToken)
    {
        ExpenseItem? expenseItem = await _expenseItemRepository.GetByIdAsync(id, cancellationToken);

        return expenseItem ?? throw new NotFoundException("Статья расхода", id);
    }

    /// <summary>
    /// Загружает категорию или бросает исключение, если её нет.
    /// </summary>
    /// <param name="categoryId">Идентификатор категории.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Найденная категория.</returns>
    /// <exception cref="NotFoundException">Категория не найдена.</exception>
    private async Task<Category> GetCategoryAsync(Guid categoryId, CancellationToken cancellationToken)
    {
        Category? category = await _categoryRepository.GetByIdAsync(categoryId, cancellationToken);

        return category ?? throw new NotFoundException("Категория", categoryId);
    }
}
