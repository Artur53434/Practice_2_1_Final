using Finance.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Finance.IntegrationTests.Infrastructure;

/// <summary>
/// Тестовый хост API: подменяет файловую базу SQLite на in-memory, сохраняя
/// применение миграций при старте приложения и весь конвейер middleware.
/// </summary>
public sealed class FinanceApiFactory: WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    /// <summary>
    /// Открывает соединение in-memory базы до создания хоста: SQLite удаляет базу,
    /// как только закрывается последнее соединение.
    /// </summary>
    public FinanceApiFactory()
    {
        _connection.Open();
    }

    /// <summary>
    /// Заменяет регистрацию контекста данных на in-memory SQLite.
    /// </summary>
    /// <param name="builder">Построитель веб-хоста теста.</param>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.UseEnvironment("Development");

        builder.ConfigureServices(services =>
        {
            // Удаляются и параметры контекста, и конфигурация провайдера, добавленная AddInfrastructure.
            services.RemoveAll<DbContextOptions<FinanceDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<FinanceDbContext>>();
            services.RemoveAll<FinanceDbContext>();

            services.AddDbContext<FinanceDbContext>(options => options.UseSqlite(_connection));
        });
    }

    /// <summary>
    /// Освобождает тестовый хост и соединение с in-memory базой.
    /// </summary>
    /// <param name="disposing">Признак освобождения управляемых ресурсов.</param>
    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            _connection.Dispose();
        }
    }
}
