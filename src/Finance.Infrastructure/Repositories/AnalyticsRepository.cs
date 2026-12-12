using Finance.Application.Abstractions;
using Finance.Application.Analytics;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Repositories;

/// <summary>
/// Репозиторий агрегированных данных аналитики на EF Core.
/// </summary>
public sealed class AnalyticsRepository: IAnalyticsRepository
{
    private readonly FinanceDbContext _context;

    /// <summary>
    /// Инициализирует репозиторий контекстом данных.
    /// </summary>
    /// <param name="context">Контекст данных EF Core.</param>
    /// <exception cref="ArgumentNullException">Контекст не передан.</exception>
    public AnalyticsRepository(FinanceDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        _context = context;
    }

    /// <summary>
    /// Возвращает фактические траты по категориям за период вместе с их месячными бюджетами.
    /// </summary>
    /// <param name="fromDate">Первая дата периода включительно.</param>
    /// <param name="toDate">Последняя дата периода включительно.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Строки отчёта по всем категориям; категории без трат имеют нулевой факт.</returns>
    public async Task<IReadOnlyList<CategoryPeriodTotal>> GetCategoryTotalsAsync(
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken)
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .Select(category => new
            {
                category.Id,
                category.Name,
                category.MonthlyBudget,
                category.IsActive,
            })
            .ToListAsync(cancellationToken);

        // Суммы decimal агрегируются в памяти: SQLite не поддерживает агрегаты по decimal.
        var facts = await (
                from transaction in _context.Transactions.AsNoTracking()
                join expenseItem in _context.ExpenseItems.AsNoTracking()
                    on transaction.ExpenseItemId equals expenseItem.Id
                where transaction.Date >= fromDate && transaction.Date <= toDate
                select new
                {
                    expenseItem.CategoryId,
                    transaction.Amount,
                })
            .ToListAsync(cancellationToken);

        var totalsByCategory = facts
            .GroupBy(fact => fact.CategoryId)
            .ToDictionary(group => group.Key, group => group.Sum(fact => fact.Amount));

        return categories
            .Select(category => new CategoryPeriodTotal(
                category.Id,
                category.Name,
                category.MonthlyBudget,
                category.IsActive,
                totalsByCategory.TryGetValue(category.Id, out decimal total) ? total : 0m))
            .OrderBy(total => total.CategoryName)
            .ToList();
    }

    /// <summary>
    /// Возвращает суммарные траты по дням за период.
    /// </summary>
    /// <param name="fromDate">Первая дата периода включительно.</param>
    /// <param name="toDate">Последняя дата периода включительно.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>
    /// По одной записи на каждый день, в который были транзакции; записи отсортированы по дате.
    /// </returns>
    public async Task<IReadOnlyList<DayAmountTotal>> GetDailyTotalsAsync(
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken cancellationToken)
    {
        // Проекция только (Date, Amount): decimal складывается в памяти, потому что SQLite
        // не умеет агрегировать decimal, а ORDER BY по decimal уходит в collation EF_DECIMAL,
        // которая парсит число в текущей культуре и падает на значениях вида «1500.0».
        var facts = await _context.Transactions
            .AsNoTracking()
            .Where(transaction => transaction.Date >= fromDate && transaction.Date <= toDate)
            .Select(transaction => new { transaction.Date, transaction.Amount })
            .ToListAsync(cancellationToken);

        return facts
            .GroupBy(fact => fact.Date)
            .Select(group => new DayAmountTotal(group.Key, group.Sum(fact => fact.Amount)))
            .OrderBy(total => total.Date)
            .ToList();
    }
}
