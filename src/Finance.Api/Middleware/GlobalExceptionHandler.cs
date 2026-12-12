using Finance.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Finance.Api.Middleware;

/// <summary>
/// Глобальный обработчик исключений: превращает доменные нарушения в ответы
/// <c>ProblemDetails</c> (RFC 7807) с корректным статус-кодом, а непредвиденные ошибки — в <c>500</c>.
/// </summary>
public sealed class GlobalExceptionHandler: IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    /// <summary>
    /// Инициализирует обработчик исключений.
    /// </summary>
    /// <param name="logger">Логгер для фиксации ошибок запроса.</param>
    /// <exception cref="ArgumentNullException">Логгер не передан.</exception>
    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        ArgumentNullException.ThrowIfNull(logger);

        _logger = logger;
    }

    /// <summary>
    /// Обрабатывает исключение запроса и записывает ответ в формате <c>ProblemDetails</c>.
    /// </summary>
    /// <param name="httpContext">Контекст текущего HTTP-запроса.</param>
    /// <param name="exception">Возникшее исключение.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns><c>true</c>, так как исключение обработано и ответ сформирован.</returns>
    /// <exception cref="ArgumentNullException">Контекст запроса не передан.</exception>
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        ProblemDetails problemDetails = CreateProblemDetails(exception);
        int statusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(
                exception,
                "Необработанная ошибка при выполнении запроса {Method} {Path}.",
                httpContext.Request.Method,
                httpContext.Request.Path);
        }
        else
        {
            _logger.LogWarning(
                exception,
                "Запрос {Method} {Path} завершён ошибкой {StatusCode}.",
                httpContext.Request.Method,
                httpContext.Request.Path,
                statusCode);
        }

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }

    /// <summary>
    /// Сопоставляет исключение с подходящим статус-кодом и описанием.
    /// </summary>
    /// <param name="exception">Возникшее исключение.</param>
    /// <returns>Описание ошибки в формате <c>ProblemDetails</c>.</returns>
    private static ProblemDetails CreateProblemDetails(Exception exception)
    {
        return exception switch
        {
            ValidationException validationException => CreateValidationProblemDetails(validationException),
            NotFoundException notFoundException => new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Объект не найден",
                Detail = notFoundException.Message,
            },
            ConflictException conflictException => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Конфликт бизнес-правил",
                Detail = conflictException.Message,
            },
            _ => new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Внутренняя ошибка сервера",
                Detail = "При обработке запроса произошла непредвиденная ошибка.",
            },
        };
    }

    /// <summary>
    /// Формирует ответ с перечнем ошибок валидации по полям.
    /// </summary>
    /// <param name="exception">Исключение валидации домена.</param>
    /// <returns>Описание ошибки с коллекцией сообщений по полям.</returns>
    private static ValidationProblemDetails CreateValidationProblemDetails(ValidationException exception)
    {
        var errors = exception.Errors
            .ToDictionary(pair => pair.Key, pair => pair.Value);

        return new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Ошибка валидации запроса",
            Detail = exception.Message,
        };
    }
}
