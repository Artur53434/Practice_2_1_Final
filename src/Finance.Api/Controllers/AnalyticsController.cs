using Finance.Application.Analytics;
using Finance.Application.Analytics.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers;

/// <summary>
/// Аналитика расходов: итог дня со «стикером» и сопоставление факта с месячным бюджетом.
/// Контроллер не содержит бизнес-логики — только вызовы <see cref="IAnalyticsService"/>.
/// </summary>
[ApiController]
[Route("api/analytics")]
[Tags("Аналитика")]
public sealed class AnalyticsController: ControllerBase
{
    private readonly IAnalyticsService _analyticsService;

    /// <summary>
    /// Инициализирует контроллер аналитики.
    /// </summary>
    /// <param name="analyticsService">Сервис аналитики.</param>
    /// <exception cref="ArgumentNullException">Сервис не передан.</exception>
    public AnalyticsController(IAnalyticsService analyticsService)
    {
        ArgumentNullException.ThrowIfNull(analyticsService);

        _analyticsService = analyticsService;
    }

    /// <summary>
    /// Возвращает суммарные траты за день и стикер дня.
    /// </summary>
    /// <param name="date">Дата в формате <c>yyyy-MM-dd</c>; если не задана — текущая дата.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Итог дня и стикер: зелёный (<c>&lt; 500 ₽</c>), жёлтый (<c>500…2000 ₽</c>), красный (<c>&gt; 2000 ₽</c>).</returns>
    /// <response code="200">Аналитика дня успешно рассчитана.</response>
    [HttpGet("daily")]
    [ProducesResponseType(typeof(DailyAnalyticsResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<DailyAnalyticsResponse>> GetDailyAsync(
        [FromQuery] DateOnly? date,
        CancellationToken cancellationToken)
    {
        DailyAnalyticsResponse analytics = await _analyticsService.GetDailyAsync(date, cancellationToken);

        return Ok(analytics);
    }

    /// <summary>
    /// Возвращает итоги месяца по категориям, их бюджетам и фактическим тратам.
    /// </summary>
    /// <param name="month">Месяц в формате <c>yyyy-MM</c>; если не задан — текущий месяц.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Отчёт по категориям с остатком бюджета и общими итогами месяца.</returns>
    /// <response code="200">Аналитика месяца успешно рассчитана.</response>
    /// <response code="400">Месяц указан в неверном формате.</response>
    [HttpGet("monthly")]
    [ProducesResponseType(typeof(MonthlyAnalyticsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<MonthlyAnalyticsResponse>> GetMonthlyAsync(
        [FromQuery] string? month,
        CancellationToken cancellationToken)
    {
        MonthlyAnalyticsResponse analytics = await _analyticsService.GetMonthlyAsync(month, cancellationToken);

        return Ok(analytics);
    }

    /// <summary>
    /// Возвращает разбивку трат одного дня по категориям.
    /// </summary>
    /// <param name="date">Дата в формате <c>yyyy-MM-dd</c>; если не задана — текущая дата.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Итог дня и категории с тратами, отсортированные по убыванию суммы.</returns>
    /// <response code="200">Разбивка рассчитана; список категорий может быть пустым.</response>
    /// <response code="400">Параметр <c>date</c> указан в неверном формате.</response>
    [HttpGet("by-category")]
    [ProducesResponseType(typeof(CategoryBreakdownResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CategoryBreakdownResponse>> GetByCategoryAsync(
        [FromQuery] DateOnly? date,
        CancellationToken cancellationToken)
    {
        CategoryBreakdownResponse analytics = await _analyticsService.GetCategoryBreakdownAsync(
            date,
            cancellationToken);

        return Ok(analytics);
    }

    /// <summary>
    /// Возвращает ряд трат по всем календарным дням месяца.
    /// </summary>
    /// <param name="month">Месяц в формате <c>yyyy-MM</c>; если не задан — текущий месяц.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>По одной записи на каждый день месяца, включая дни без трат, со стикером дня.</returns>
    /// <response code="200">Ряд рассчитан.</response>
    /// <response code="400">Параметр <c>month</c> указан в неверном формате.</response>
    [HttpGet("daily-series")]
    [ProducesResponseType(typeof(DailySeriesResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DailySeriesResponse>> GetDailySeriesAsync(
        [FromQuery] string? month,
        CancellationToken cancellationToken)
    {
        DailySeriesResponse analytics = await _analyticsService.GetDailySeriesAsync(month, cancellationToken);

        return Ok(analytics);
    }
}
