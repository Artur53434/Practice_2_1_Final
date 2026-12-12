using FluentValidation;
using FluentValidation.Results;
using DomainValidationException = Finance.Domain.Exceptions.ValidationException;

namespace Finance.Application.Common;

/// <summary>
/// Преобразование результата проверки FluentValidation в доменное исключение валидации,
/// чтобы слой API возвращал единый ответ <c>ProblemDetails</c> и для DTO, и для инвариантов домена.
/// </summary>
internal static class ValidationExtensions
{
    /// <summary>
    /// Проверяет входной DTO и, если найдены ошибки, бросает доменное исключение валидации
    /// со всеми сообщениями, сгруппированными по полям.
    /// </summary>
    /// <typeparam name="T">Тип проверяемого DTO.</typeparam>
    /// <param name="validator">Валидатор, зарегистрированный в DI для типа <typeparamref name="T"/>.</param>
    /// <param name="instance">Проверяемый экземпляр DTO.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача, завершающаяся после успешной проверки.</returns>
    /// <exception cref="ArgumentNullException">Валидатор или DTO не переданы.</exception>
    /// <exception cref="DomainValidationException">DTO не прошёл валидацию.</exception>
    public static async Task EnsureValidAsync<T>(
        this IValidator<T> validator,
        T instance,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(validator);
        ArgumentNullException.ThrowIfNull(instance);

        ValidationResult result = await validator.ValidateAsync(instance, cancellationToken);

        if (result.IsValid)
        {
            return;
        }

        var errors = result.Errors
            .GroupBy(failure => failure.PropertyName)
            .ToDictionary(
                group => group.Key,
                group => group.Select(failure => failure.ErrorMessage).ToArray());

        throw new DomainValidationException(errors);
    }
}
