namespace Finance.Domain.Exceptions;

/// <summary>
/// Исключение нарушения инвариантов предметной области. Несёт словарь ошибок
/// в формате «поле → сообщения», который слой API переносит в <c>ProblemDetails.Errors</c>
/// и возвращает статус <c>400 Bad Request</c>.
/// </summary>
public sealed class ValidationException: DomainException
{
    /// <summary>
    /// Инициализирует исключение без привязки ошибок к конкретным полям.
    /// </summary>
    /// <param name="message">Описание нарушения, пригодное для показа клиенту.</param>
    public ValidationException(string message)
        : base(message)
    {
        Errors = new Dictionary<string, string[]>(StringComparer.Ordinal);
    }

    /// <summary>
    /// Инициализирует исключение с набором ошибок по полям.
    /// </summary>
    /// <param name="errors">Словарь «имя поля → массив сообщений об ошибках».</param>
    /// <exception cref="ArgumentNullException">Словарь ошибок равен <c>null</c>.</exception>
    public ValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base("Запрос содержит ошибки валидации.")
    {
        ArgumentNullException.ThrowIfNull(errors);

        Errors = errors;
    }

    /// <summary>
    /// Создаёт исключение с единственной ошибкой конкретного поля.
    /// </summary>
    /// <param name="fieldName">Имя поля, к которому относится ошибка.</param>
    /// <param name="message">Сообщение об ошибке.</param>
    /// <returns>Исключение с одной ошибкой поля.</returns>
    public static ValidationException ForField(string fieldName, string message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fieldName);
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        var errors = new Dictionary<string, string[]>(StringComparer.Ordinal)
        {
            [fieldName] = [message],
        };

        return new ValidationException(errors);
    }

    /// <summary>
    /// Возвращает ошибки валидации в формате «поле → сообщения».
    /// </summary>
    /// <value>Словарь ошибок; пустой, если ошибки не привязаны к полям.</value>
    public IReadOnlyDictionary<string, string[]> Errors { get; }
}
