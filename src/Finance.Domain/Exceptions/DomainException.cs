namespace Finance.Domain.Exceptions;

/// <summary>
/// Базовый тип для всех нарушений бизнес-правил предметной области.
/// Слой API превращает наследников этого типа в ответы <c>ProblemDetails</c>
/// с соответствующим статус-кодом, поэтому домен не знает об HTTP.
/// </summary>
public abstract class DomainException: Exception
{
    /// <summary>
    /// Инициализирует исключение с текстовым описанием нарушения.
    /// </summary>
    /// <param name="message">Описание нарушения, пригодное для показа клиенту.</param>
    protected DomainException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Инициализирует исключение с текстовым описанием нарушения и внутренней причиной.
    /// </summary>
    /// <param name="message">Описание нарушения, пригодное для показа клиенту.</param>
    /// <param name="innerException">Внутреннее исключение, ставшее причиной нарушения.</param>
    protected DomainException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
