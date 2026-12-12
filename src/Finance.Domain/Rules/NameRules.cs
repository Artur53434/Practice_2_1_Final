using Finance.Domain.Constants;
using Finance.Domain.Exceptions;

namespace Finance.Domain.Rules;

/// <summary>
/// Общие правила нормализации названий сущностей предметной области.
/// </summary>
public static class NameRules
{
    /// <summary>
    /// Убирает обрамляющие пробелы и проверяет длину названия.
    /// </summary>
    /// <param name="name">Исходное название.</param>
    /// <param name="entityName">Название сущности в родительном падеже для текста ошибки.</param>
    /// <param name="propertyName">Имя свойства для привязки ошибки валидации.</param>
    /// <returns>Название без обрамляющих пробелов.</returns>
    /// <exception cref="ValidationException">Название пустое или превышает допустимую длину.</exception>
    public static string Normalize(string name, string entityName, string propertyName)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(entityName);

        string normalized = name.Trim();

        if (normalized.Length < FinanceLimits.MinNameLength)
        {
            throw ValidationException.ForField(
                propertyName,
                $"Название {entityName} обязательно для заполнения.");
        }

        if (normalized.Length > FinanceLimits.MaxNameLength)
        {
            throw ValidationException.ForField(
                propertyName,
                $"Название {entityName} не должно превышать {FinanceLimits.MaxNameLength} символов.");
        }

        return normalized;
    }
}
