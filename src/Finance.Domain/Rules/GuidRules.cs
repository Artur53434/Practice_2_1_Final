using Finance.Domain.Exceptions;

namespace Finance.Domain.Rules;

/// <summary>
/// Общие проверки идентификаторов сущностей.
/// </summary>
public static class GuidRules
{
    /// <summary>
    /// Проверяет, что идентификатор задан.
    /// </summary>
    /// <param name="value">Проверяемый идентификатор.</param>
    /// <param name="propertyName">Имя свойства для привязки ошибки валидации.</param>
    /// <param name="message">Сообщение об ошибке.</param>
    /// <returns>Исходный идентификатор, если он не пуст.</returns>
    /// <exception cref="ValidationException">Идентификатор равен <see cref="Guid.Empty"/>.</exception>
    public static Guid EnsureNotEmpty(Guid value, string propertyName, string message)
    {
        if (value == Guid.Empty)
        {
            throw ValidationException.ForField(propertyName, message);
        }

        return value;
    }
}
