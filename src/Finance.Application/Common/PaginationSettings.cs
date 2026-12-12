namespace Finance.Application.Common;

/// <summary>
/// Ограничения пагинации списков в API. Значения собраны в одном месте,
/// чтобы избежать магических чисел в контроллерах и сервисах.
/// </summary>
public static class PaginationSettings
{
    /// <summary>
    /// Номер страницы по умолчанию.
    /// </summary>
    public const int DefaultPage = 1;

    /// <summary>
    /// Размер страницы по умолчанию.
    /// </summary>
    public const int DefaultPageSize = 20;

    /// <summary>
    /// Максимально допустимый размер страницы.
    /// </summary>
    public const int MaxPageSize = 100;
}
