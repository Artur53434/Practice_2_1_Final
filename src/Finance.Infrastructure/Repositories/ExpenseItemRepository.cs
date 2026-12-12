using Finance.Application.Abstractions;
using Finance.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Repositories;

/// <summary>
/// Репозиторий статей расходов на EF Core.
/// </summary>
public sealed class ExpenseItemRepository: IExpenseItemRepository
{
    private readonly FinanceDbContext _context;

    /// <summary>
    /// Инициализирует репозиторий контекстом данных.
    /// </summary>
    /// <param name="context">Контекст данных EF Core.</param>
    /// <exception cref="ArgumentNullException">Контекст не передан.</exception>
    public ExpenseItemRepository(FinanceDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        _context = context;
    }

    /// <summary>
    /// Возвращает список статей расходов.
    /// </summary>
    /// <param name="categoryId">Фильтр по категории; <c>null</c> — все категории.</param>
    /// <param name="includeInactive">Включать ли неактивные статьи.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Статьи с загруженной категорией, отсортированные по названию категории и статьи.</returns>
    public async Task<IReadOnlyList<ExpenseItem>> GetAllAsync(
        Guid? categoryId,
        bool includeInactive,
        CancellationToken cancellationToken)
    {
        IQueryable<ExpenseItem> query = _context.ExpenseItems
            .AsNoTracking()
            .Include(expenseItem => expenseItem.Category);

        if (categoryId.HasValue)
        {
            query = query.Where(expenseItem => expenseItem.CategoryId == categoryId.Value);
        }

        if (!includeInactive)
        {
            query = query.Where(expenseItem => expenseItem.IsActive);
        }

        return await query
            .OrderBy(expenseItem => expenseItem.Category!.Name)
            .ThenBy(expenseItem => expenseItem.Name)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Возвращает статью расходов по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор статьи.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Статья с загруженной категорией либо <c>null</c>, если запись не найдена.</returns>
    public async Task<ExpenseItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.ExpenseItems
            .Include(expenseItem => expenseItem.Category)
            .FirstOrDefaultAsync(expenseItem => expenseItem.Id == id, cancellationToken);
    }

    /// <summary>
    /// Проверяет, существует ли статья с таким названием внутри категории (без учёта регистра).
    /// </summary>
    /// <param name="name">Проверяемое название.</param>
    /// <param name="categoryId">Идентификатор категории.</param>
    /// <param name="excludeId">Идентификатор статьи, исключаемой из проверки.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns><c>true</c>, если статья с таким названием в категории уже есть.</returns>
    public async Task<bool> ExistsWithNameAsync(
        string name,
        Guid categoryId,
        Guid? excludeId,
        CancellationToken cancellationToken)
    {
        // Коллация SQLite NOCASE сворачивает только латиницу, поэтому названия на кириллице
        // в SQL не считаются совпадающими. Сравниваем имена в памяти без учёта регистра.
        List<string> existingNames = await _context.ExpenseItems
            .AsNoTracking()
            .Where(expenseItem => expenseItem.CategoryId == categoryId
                && (excludeId == null || expenseItem.Id != excludeId))
            .Select(expenseItem => expenseItem.Name)
            .ToListAsync(cancellationToken);

        return existingNames.Any(existing => string.Equals(existing, name, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Проверяет, есть ли у статьи транзакции.
    /// </summary>
    /// <param name="expenseItemId">Идентификатор статьи.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns><c>true</c>, если у статьи есть хотя бы одна транзакция.</returns>
    public async Task<bool> HasTransactionsAsync(Guid expenseItemId, CancellationToken cancellationToken)
    {
        return await _context.Transactions
            .AsNoTracking()
            .AnyAsync(transaction => transaction.ExpenseItemId == expenseItemId, cancellationToken);
    }

    /// <summary>
    /// Добавляет статью расходов в контекст данных.
    /// </summary>
    /// <param name="expenseItem">Созданная статья.</param>
    public void Add(ExpenseItem expenseItem)
    {
        ArgumentNullException.ThrowIfNull(expenseItem);

        _context.ExpenseItems.Add(expenseItem);
    }

    /// <summary>
    /// Помечает статью расходов на удаление.
    /// </summary>
    /// <param name="expenseItem">Удаляемая статья.</param>
    public void Remove(ExpenseItem expenseItem)
    {
        ArgumentNullException.ThrowIfNull(expenseItem);

        _context.ExpenseItems.Remove(expenseItem);
    }
}
