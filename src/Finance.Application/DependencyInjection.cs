using Finance.Application.Analytics;
using Finance.Application.Categories;
using Finance.Application.ExpenseItems;
using Finance.Application.Transactions;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Application;

/// <summary>
/// Регистрация прикладного слоя в контейнере зависимостей.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Добавляет сервисы сценариев и все валидаторы FluentValidation из текущей сборки.
    /// </summary>
    /// <param name="services">Коллекция сервисов приложения.</param>
    /// <returns>Та же коллекция сервисов для построения цепочки вызовов.</returns>
    /// <exception cref="ArgumentNullException">Коллекция сервисов не передана.</exception>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IExpenseItemService, ExpenseItemService>();
        services.AddScoped<TransactionDomainService>();
        services.AddScoped<ITransactionService, TransactionService>();
        services.AddScoped<IAnalyticsService, AnalyticsService>();

        return services;
    }
}
