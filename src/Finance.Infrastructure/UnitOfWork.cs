using Finance.Application.Abstractions;

namespace Finance.Infrastructure;

/// <summary>
/// Реализация единицы работы поверх <see cref="FinanceDbContext"/>.
/// </summary>
public sealed class UnitOfWork: IUnitOfWork
{
    private readonly FinanceDbContext _context;

    /// <summary>
    /// Инициализирует единицу работы контекстом данных.
    /// </summary>
    /// <param name="context">Контекст данных EF Core.</param>
    /// <exception cref="ArgumentNullException">Контекст не передан.</exception>
    public UnitOfWork(FinanceDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        _context = context;
    }

    /// <summary>
    /// Сохраняет все изменения, отслеживаемые контекстом данных.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Количество затронутых записей.</returns>
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
