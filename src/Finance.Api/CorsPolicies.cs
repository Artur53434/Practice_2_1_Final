namespace Finance.Api;

/// <summary>
/// Имена политик CORS, используемых приложением.
/// </summary>
public static class CorsPolicies
{
    /// <summary>
    /// Политика доступа для клиентского приложения на Vue.js: разрешает origin'ы
    /// из конфигурации <c>Cors:AllowedOrigins</c>, любые заголовки и методы.
    /// </summary>
    public const string AllowVueFrontend = "AllowVueFrontend";
}
