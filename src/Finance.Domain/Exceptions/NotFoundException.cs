namespace Finance.Domain.Exceptions;

/// <summary>
/// Исключение «объект не найден». Слой API отображает его в статус <c>404 Not Found</c>.
/// </summary>
public sealed class NotFoundException: DomainException
{
    /// <summary>
    /// Инициализирует исключение с произвольным описанием отсутствующего объекта.
    /// </summary>
    /// <param name="message">Описание нарушения, пригодное для показа клиенту.</param>
    public NotFoundException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Инициализирует исключение для объекта с указанным именем сущности и идентификатором.
    /// </summary>
    /// <param name="entityName">Человекочитаемое имя сущности, например «Категория».</param>
    /// <param name="id">Идентификатор, по которому объект не найден.</param>
    public NotFoundException(string entityName, Guid id)
        : base($"Объект «{entityName}» с идентификатором {id} не найден.")
    {
    }
}
