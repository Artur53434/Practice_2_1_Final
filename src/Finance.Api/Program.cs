using System.Text.Json.Serialization;
using Finance.Api;
using Finance.Api.Middleware;
using Finance.Application;
using Finance.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

const string ApiDocumentationFile = "Finance.Api.xml";
const string ApplicationDocumentationFile = "Finance.Application.xml";
const string SwaggerDocumentName = "v1";

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

string connectionString = builder.Configuration.GetConnectionString("Default")
    ?? "Data Source=finance.db";

builder.Services.AddApplication();
builder.Services.AddInfrastructure(connectionString);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        // Перечисления отдаются строками: стикер дня должен быть читаемым в JSON (Green/Yellow/Red).
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc(SwaggerDocumentName, new()
    {
        Title = "Учёт личных финансов и бюджетирование",
        Version = SwaggerDocumentName,
        Description = "REST API учёта расходов: категории, статьи расходов, транзакции и аналитика.",
    });

    string apiDocumentation = Path.Combine(AppContext.BaseDirectory, ApiDocumentationFile);
    string applicationDocumentation = Path.Combine(AppContext.BaseDirectory, ApplicationDocumentationFile);

    if (File.Exists(apiDocumentation))
    {
        options.IncludeXmlComments(apiDocumentation, includeControllerXmlComments: true);
    }

    if (File.Exists(applicationDocumentation))
    {
        options.IncludeXmlComments(applicationDocumentation);
    }
});

builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicies.AllowVueFrontend, policy =>
    {
        string[] allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
        policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod();
    });
});

WebApplication app = builder.Build();

await ApplyMigrationsAsync(app);

app.UseExceptionHandler();
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint($"/swagger/{SwaggerDocumentName}/swagger.json", "Finance API v1");
});
app.UseCors(CorsPolicies.AllowVueFrontend);

app.MapControllers();

await app.RunAsync();

// Применяет неприменённые миграции EF Core при старте приложения,
// чтобы база SQLite создавалась автоматически при первом запуске.
// XML-документация здесь невозможна: ApplyMigrationsAsync — локальная функция,
// а не член типа (компилятор сообщает CS1587).
static async Task ApplyMigrationsAsync(WebApplication application)
{
    await using AsyncServiceScope scope = application.Services.CreateAsyncScope();
    FinanceDbContext dbContext = scope.ServiceProvider.GetRequiredService<FinanceDbContext>();

    await dbContext.Database.MigrateAsync();
}

/// <summary>
/// Неявно генерируемая точка входа приложения. Объявлена явно как <c>partial</c>,
/// чтобы интеграционные тесты могли использовать <c>WebApplicationFactory&lt;Program&gt;</c>.
/// </summary>
public partial class Program
{
}
