using System.Text.Json;
using System.Text.Json.Serialization;

namespace Finance.IntegrationTests.Infrastructure;

/// <summary>
/// Настройки JSON, повторяющие конфигурацию API: camelCase и перечисления строками
/// (стикер дня приходит как <c>"Green"</c>, <c>"Yellow"</c> или <c>"Red"</c>).
/// </summary>
public static class TestJsonOptions
{
    /// <summary>
    /// Общие настройки десериализации ответов API в тестах.
    /// </summary>
    public static JsonSerializerOptions Default { get; } = CreateDefault();

    private static JsonSerializerOptions CreateDefault()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        options.Converters.Add(new JsonStringEnumConverter());

        return options;
    }
}
