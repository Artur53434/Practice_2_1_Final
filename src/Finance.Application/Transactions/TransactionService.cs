using Finance.Application.Abstractions;
using Finance.Application.Common;
using Finance.Application.Transactions.DTO;
using Finance.Application.Transactions.Mapping;
using Finance.Domain.Entities;
using Finance.Domain.Exceptions;
using FluentValidation;
using DomainValidationException = Finance.Domain.Exceptions.ValidationException;

namespace Finance.Application.Transactions;

/// <summary>
/// Реализация сценариев работы с транзакциями расходов.
/// Бизнес-правила вынесены в <see cref="TransactionDomainService"/>, здесь только координация.
/// </summary>
public sealed class TransactionService: ITransactionService
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly IExpenseItemRepository _expenseItemRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TransactionDomainService _transactionDomainService;
    private readonly IValidator<CreateTransactionRequest> _createValidator;
    private readonly IValidator<UpdateTransactionRequest> _updateValidator;

    /// <summary>
    /// Инициализирует сервис транзакций.
    /// </summary>
    /// <param name="transactionRepository">Репозиторий транзакций.</param>
    /// <param name="expenseItemRepository">Репозиторий статей расхода.</param>
    /// <param name="unitOfWork">Единица работы для сохранения изменений.</param>
    /// <param name="transactionDomainService">Доменный сервис правил транзакций.</param>
    /// <param name="createValidator">Валидатор запроса на создание транзакции.</param>
    /// <param name="updateValidator">Валидатор запроса на изменение транзакции.</param>
    /// <exception cref="ArgumentNullException">Любая из зависимостей не передана.</exception>
    public TransactionService(
        ITransactionRepository transactionRepository,
        IExpenseItemRepository expenseItemRepository,
        IUnitOfWork unitOfWork,
        TransactionDomainService transactionDomainService,
        IValidator<CreateTransactionRequest> createValidator,
        IValidator<UpdateTransactionRequest> updateValidator)
    {
        ArgumentNullException.ThrowIfNull(transactionRepository);
        ArgumentNullException.ThrowIfNull(expenseItemRepository);
        ArgumentNullException.ThrowIfNull(unitOfWork);
        ArgumentNullException.ThrowIfNull(transactionDomainService);
        ArgumentNullException.ThrowIfNull(createValidator);
        ArgumentNullException.ThrowIfNull(updateValidator);

        _transactionRepository = transactionRepository;
        _expenseItemRepository = expenseItemRepository;
        _unitOfWork = unitOfWork;
        _transactionDomainService = transactionDomainService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    /// <summary>
    /// Возвращает страницу транзакций за всё время, за конкретный день или за месяц.
    /// </summary>
    /// <param name="query">Параметры фильтрации и пагинации.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Страница транзакций с метаданными пагинации.</returns>
    /// <exception cref="DomainValidationException">Параметры фильтра или пагинации некорректны.</exception>
    public async Task<PagedResult<TransactionResponse>> GetPagedAsync(
        TransactionQuery query,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        (DateOnly? fromDate, DateOnly? toDate) = ResolvePeriod(query);
        int page = ResolvePage(query.Page);
        int pageSize = ResolvePageSize(query.PageSize);

        PagedResult<Transaction> pageResult = await _transactionRepository.GetPagedAsync(
            fromDate,
            toDate,
            page,
            pageSize,
            cancellationToken);

        var items = pageResult.Items
            .Select(transaction => transaction.ToDto())
            .ToList();

        return new PagedResult<TransactionResponse>(items, pageResult.Page, pageResult.PageSize, pageResult.TotalCount);
    }

    /// <summary>
    /// Возвращает транзакцию по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор транзакции.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>DTO транзакции.</returns>
    /// <exception cref="NotFoundException">Транзакция не найдена.</exception>
    public async Task<TransactionResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        Transaction transaction = await GetRequiredAsync(id, cancellationToken);

        return transaction.ToDto();
    }

    /// <summary>
    /// Создаёт транзакцию расхода.
    /// </summary>
    /// <param name="request">Данные новой транзакции.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>DTO созданной транзакции.</returns>
    /// <exception cref="DomainValidationException">Данные не прошли валидацию.</exception>
    /// <exception cref="NotFoundException">Статья расхода не найдена.</exception>
    /// <exception cref="ConflictException">Статья неактивна или превышен дневной лимит.</exception>
    public async Task<TransactionResponse> CreateAsync(
        CreateTransactionRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        await _createValidator.EnsureValidAsync(request, cancellationToken);

        ExpenseItem expenseItem = await GetExpenseItemAsync(request.ExpenseItemId, cancellationToken);

        TransactionDomainService.EnsureExpenseItemIsActive(expenseItem);

        await _transactionDomainService.EnsureDailyLimitIsNotExceededAsync(
            request.Date,
            request.Amount,
            null,
            cancellationToken);

        var transaction = new Transaction(request.Date, request.Amount, request.Comment, expenseItem.Id);

        _transactionRepository.Add(transaction);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return transaction.ToDto(expenseItem);
    }

    /// <summary>
    /// Изменяет транзакцию расхода.
    /// </summary>
    /// <param name="id">Идентификатор изменяемой транзакции.</param>
    /// <param name="request">Новые значения полей транзакции.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>DTO обновлённой транзакции.</returns>
    /// <exception cref="DomainValidationException">Данные не прошли валидацию.</exception>
    /// <exception cref="NotFoundException">Транзакция или статья не найдены.</exception>
    /// <exception cref="ConflictException">Статья «заморожена», новая статья неактивна или превышен лимит.</exception>
    public async Task<TransactionResponse> UpdateAsync(
        Guid id,
        UpdateTransactionRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        await _updateValidator.EnsureValidAsync(request, cancellationToken);

        Transaction transaction = await GetRequiredAsync(id, cancellationToken);
        ExpenseItem requestedExpenseItem = await GetExpenseItemAsync(request.ExpenseItemId, cancellationToken);

        ExpenseItem currentExpenseItem = transaction.ExpenseItem
            ?? throw new NotFoundException("Статья расхода", transaction.ExpenseItemId);

        TransactionDomainService.EnsureExpenseItemChangeIsAllowed(currentExpenseItem, requestedExpenseItem);

        // Из дневного итога исключается сама изменяемая транзакция, иначе её старая сумма считалась бы дважды.
        await _transactionDomainService.EnsureDailyLimitIsNotExceededAsync(
            request.Date,
            request.Amount,
            transaction.Id,
            cancellationToken);

        transaction.Update(request.Date, request.Amount, request.Comment, requestedExpenseItem.Id);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return transaction.ToDto(requestedExpenseItem);
    }

    /// <summary>
    /// Удаляет транзакцию расхода.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой транзакции.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача, завершающаяся после удаления.</returns>
    /// <exception cref="NotFoundException">Транзакция не найдена.</exception>
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        Transaction transaction = await GetRequiredAsync(id, cancellationToken);

        _transactionRepository.Remove(transaction);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Определяет границы периода по фильтру запроса.
    /// </summary>
    /// <param name="query">Параметры фильтрации.</param>
    /// <returns>Границы периода включительно; обе границы <c>null</c> — за всё время.</returns>
    /// <exception cref="DomainValidationException">Одновременно заданы date и month или месяц некорректен.</exception>
    private static (DateOnly? FromDate, DateOnly? ToDate) ResolvePeriod(TransactionQuery query)
    {
        string month = query.Month ?? string.Empty;
        bool hasMonth = !string.IsNullOrWhiteSpace(month);

        if (query.Date.HasValue && hasMonth)
        {
            throw DomainValidationException.ForField(
                "month",
                "Параметры date и month взаимоисключающие: укажите только один из них.");
        }

        if (query.Date.HasValue)
        {
            return (query.Date.Value, query.Date.Value);
        }

        if (hasMonth)
        {
            DateOnly monthStart = PeriodParser.ParseMonthStart(month);

            return (monthStart, PeriodParser.GetMonthEnd(monthStart));
        }

        return (null, null);
    }

    /// <summary>
    /// Проверяет и подставляет номер страницы.
    /// </summary>
    /// <param name="page">Номер страницы из запроса; может быть <c>null</c>.</param>
    /// <returns>Корректный номер страницы.</returns>
    /// <exception cref="DomainValidationException">Номер страницы меньше 1.</exception>
    private static int ResolvePage(int? page)
    {
        if (!page.HasValue)
        {
            return PaginationSettings.DefaultPage;
        }

        if (page.Value < 1)
        {
            throw DomainValidationException.ForField("page", "Номер страницы должен быть не меньше 1.");
        }

        return page.Value;
    }

    /// <summary>
    /// Проверяет и подставляет размер страницы.
    /// </summary>
    /// <param name="pageSize">Размер страницы из запроса; может быть <c>null</c>.</param>
    /// <returns>Корректный размер страницы.</returns>
    /// <exception cref="DomainValidationException">Размер страницы вне допустимого диапазона.</exception>
    private static int ResolvePageSize(int? pageSize)
    {
        if (!pageSize.HasValue)
        {
            return PaginationSettings.DefaultPageSize;
        }

        if (pageSize.Value < 1 || pageSize.Value > PaginationSettings.MaxPageSize)
        {
            throw DomainValidationException.ForField(
                "pageSize",
                $"Размер страницы должен быть в диапазоне от 1 до {PaginationSettings.MaxPageSize}.");
        }

        return pageSize.Value;
    }

    /// <summary>
    /// Загружает транзакцию со статьёй и категорией или бросает исключение, если её нет.
    /// </summary>
    /// <param name="id">Идентификатор транзакции.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Найденная транзакция.</returns>
    /// <exception cref="NotFoundException">Транзакция не найдена.</exception>
    private async Task<Transaction> GetRequiredAsync(Guid id, CancellationToken cancellationToken)
    {
        Transaction? transaction = await _transactionRepository.GetByIdAsync(id, cancellationToken);

        return transaction ?? throw new NotFoundException("Транзакция", id);
    }

    /// <summary>
    /// Загружает статью расхода вместе с категорией или бросает исключение, если её нет.
    /// </summary>
    /// <param name="expenseItemId">Идентификатор статьи.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Найденная статья расхода.</returns>
    /// <exception cref="NotFoundException">Статья не найдена.</exception>
    private async Task<ExpenseItem> GetExpenseItemAsync(Guid expenseItemId, CancellationToken cancellationToken)
    {
        ExpenseItem? expenseItem = await _expenseItemRepository.GetByIdAsync(expenseItemId, cancellationToken);

        return expenseItem ?? throw new NotFoundException("Статья расхода", expenseItemId);
    }
}
