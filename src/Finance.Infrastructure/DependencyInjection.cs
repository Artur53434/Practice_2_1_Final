using Finance.Application.Abstractions;
using Finance.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Infrastructure;

/// <summary>
/// Регистрация слоя доступа к данным в контейнере зависимостей.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Добавляет контекст данных EF Core, репозитории и единицу работы.
    /// </summary>
    /// <param name="services">Коллекция сервисов приложения.</param>
    /// <param name="connectionString">Строка подключения к базе данных SQLite.</param>
    /// <returns>Та же коллекция сервисов для построения цепочки вызовов.</returns>
    /// <exception cref="ArgumentNullException">Коллекция сервисов не передана.</exception>
    /// <exception cref="ArgumentException">Строка подключения пуста.</exception>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<FinanceDbContext>(options => options.UseSqlite(connectionString));

        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IExpenseItemRepository, ExpenseItemRepository>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<IAnalyticsRepository, AnalyticsRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
