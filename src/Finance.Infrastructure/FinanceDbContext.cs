using Finance.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure;

/// <summary>
/// Контекст данных сервиса учёта личных финансов. Единственная точка доступа к БД,
/// все запросы выполняются через EF Core.
/// </summary>
public sealed class FinanceDbContext: DbContext
{
    /// <summary>
    /// Инициализирует контекст с параметрами, предоставленными DI-контейнером.
    /// </summary>
    /// <param name="options">Параметры подключения к базе данных и поведение EF Core.</param>
    public FinanceDbContext(DbContextOptions<FinanceDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Набор категорий расходов.
    /// </summary>
    public DbSet<Category> Categories => Set<Category>();

    /// <summary>
    /// Набор статей расходов.
    /// </summary>
    public DbSet<ExpenseItem> ExpenseItems => Set<ExpenseItem>();

    /// <summary>
    /// Набор транзакций расходов.
    /// </summary>
    public DbSet<Transaction> Transactions => Set<Transaction>();

    /// <summary>
    /// Применяет конфигурации сущностей из текущей сборки.
    /// </summary>
    /// <param name="modelBuilder">Построитель модели EF Core.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FinanceDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
