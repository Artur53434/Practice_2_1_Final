using Finance.Application.Abstractions;
using Finance.Application.Common;
using Finance.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Repositories;

/// <summary>
/// Репозиторий транзакций расходов на EF Core.
/// </summary>
public sealed class TransactionRepository: ITransactionRepository
{
    private readonly FinanceDbContext _context;

    /// <summary>
    /// Инициализирует репозиторий контекстом данных.
    /// </summary>
    /// <param name="context">Контекст данных EF Core.</param>
    /// <exception cref="ArgumentNullException">Контекст не передан.</exception>
    public TransactionRepository(FinanceDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        _context = context;
    }

    /// <summary>
    /// Возвращает страницу транзакций в заданном диапазоне дат.
    /// </summary>
    /// <param name="fromDate">Начало диапазона включительно; <c>null</c> — без нижней границы.</param>
    /// <param name="toDate">Конец диапазона включительно; <c>null</c> — без верхней границы.</param>
    /// <param name="page">Номер страницы, начиная с 1.</param>
    /// <param name="pageSize">Размер страницы.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Страница транзакций с загруженной статьёй и её категорией.</returns>
    public async Task<PagedResult<Transaction>> GetPagedAsync(
        DateOnly? fromDate,
        DateOnly? toDate,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        // Навигация ExpenseItem объявлена nullable, но Include гарантирует её загрузку при наличии строки;
        // null-forgiving нужен только чтобы удовлетворить анализ nullable внутри дерева выражений EF Core.
        IQueryable<Transaction> query = _context.Transactions
            .AsNoTracking()
            .Include(transaction => transaction.ExpenseItem)
            .ThenInclude(expenseItem => expenseItem!.Category);

        if (fromDate.HasValue)
        {
            query = query.Where(transaction => transaction.Date >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            query = query.Where(transaction => transaction.Date <= toDate.Value);
        }

        int totalCount = await query.CountAsync(cancellationToken);

        // SQLite хранит decimal как TEXT, поэтому сортировку по Amount провайдер выполняет через
        // collation EF_DECIMAL, которая парсит значение в текущей культуре и падает на «1500.0»
        // при культуре с запятой-разделителем. Порядок внутри дня стабилизируем по Id.
        List<Transaction> items = await query
            .OrderByDescending(transaction => transaction.Date)
            .ThenBy(transaction => transaction.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Transaction>(items, page, pageSize, totalCount);
    }

    /// <summary>
    /// Возвращает транзакцию по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор транзакции.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Транзакция с загруженной статьёй и категорией либо <c>null</c>, если запись не найдена.</returns>
    public async Task<Transaction?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Transactions
            .Include(transaction => transaction.ExpenseItem)
            .ThenInclude(expenseItem => expenseItem!.Category)
            .FirstOrDefaultAsync(transaction => transaction.Id == id, cancellationToken);
    }

    /// <summary>
    /// Считает суммарную сумму трат за конкретный день.
    /// </summary>
    /// <param name="date">Дата, за которую считается итог.</param>
    /// <param name="excludedTransactionId">Транзакция, исключаемая из подсчёта при обновлении суммы.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Суммарная сумма всех транзакций дня в рублях.</returns>
    public async Task<decimal> GetDailyTotalAsync(
        DateOnly date,
        Guid? excludedTransactionId,
        CancellationToken cancellationToken)
    {
        // Провайдер SQLite не умеет агрегировать decimal на стороне БД (decimal хранится как TEXT),
        // поэтому нужные суммы загружаются и складываются в памяти с сохранением точности.
        List<decimal> amounts = await _context.Transactions
            .AsNoTracking()
            .Where(transaction => transaction.Date == date
                && (excludedTransactionId == null || transaction.Id != excludedTransactionId))
            .Select(transaction => transaction.Amount)
            .ToListAsync(cancellationToken);

        return amounts.Sum();
    }

    /// <summary>
    /// Добавляет транзакцию в контекст данных.
    /// </summary>
    /// <param name="transaction">Созданная транзакция.</param>
    public void Add(Transaction transaction)
    {
        ArgumentNullException.ThrowIfNull(transaction);

        _context.Transactions.Add(transaction);
    }

    /// <summary>
    /// Помечает транзакцию на удаление.
    /// </summary>
    /// <param name="transaction">Удаляемая транзакция.</param>
    public void Remove(Transaction transaction)
    {
        ArgumentNullException.ThrowIfNull(transaction);

        _context.Transactions.Remove(transaction);
    }
}
