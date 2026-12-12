using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Finance.Infrastructure;

/// <summary>
/// Фабрика контекста для инструментов EF Core (<c>dotnet ef</c>). Позволяет создавать
/// миграции, не поднимая веб-хост API и не завися от его DI-контейнера.
/// </summary>
public sealed class FinanceDbContextFactory: IDesignTimeDbContextFactory<FinanceDbContext>
{
    /// <summary>
    /// Имя файла базы данных SQLite, используемого по умолчанию при создании миграций.
    /// </summary>
    public const string DesignTimeConnectionString = "Data Source=finance.db";

    /// <summary>
    /// Создаёт контекст для операций design-time (генерация и применение миграций).
    /// </summary>
    /// <param name="args">Аргументы командной строки инструментов EF Core; не используются.</param>
    /// <returns>Настроенный контекст данных.</returns>
    public FinanceDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<FinanceDbContext>();
        optionsBuilder.UseSqlite(DesignTimeConnectionString);

        return new FinanceDbContext(optionsBuilder.Options);
    }
}
