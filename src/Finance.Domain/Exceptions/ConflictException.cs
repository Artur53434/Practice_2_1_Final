namespace Finance.Domain.Exceptions;

/// <summary>
/// Исключение конфликта бизнес-правил (например, попытка удалить связанную сущность
/// или превысить дневной лимит). Слой API отображает его в статус <c>409 Conflict</c>.
/// </summary>
public sealed class ConflictException: DomainException
{
    /// <summary>
    /// Инициализирует исключение конфликта с описанием причины.
    /// </summary>
    /// <param name="message">Описание конфликта, пригодное для показа клиенту.</param>
    public ConflictException(string message)
        : base(message)
    {
    }
}
