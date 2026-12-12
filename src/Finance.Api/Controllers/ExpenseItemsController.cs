using Finance.Application.ExpenseItems;
using Finance.Application.ExpenseItems.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers;

/// <summary>
/// Операции над статьями расходов: список, чтение, создание, изменение и удаление.
/// Контроллер не содержит бизнес-логики — только вызовы <see cref="IExpenseItemService"/>.
/// </summary>
[ApiController]
[Route("api/expense-items")]
[Tags("Статьи расходов")]
public sealed class ExpenseItemsController: ControllerBase
{
    private readonly IExpenseItemService _expenseItemService;

    /// <summary>
    /// Инициализирует контроллер статей расходов.
    /// </summary>
    /// <param name="expenseItemService">Сервис статей расходов.</param>
    /// <exception cref="ArgumentNullException">Сервис не передан.</exception>
    public ExpenseItemsController(IExpenseItemService expenseItemService)
    {
        ArgumentNullException.ThrowIfNull(expenseItemService);

        _expenseItemService = expenseItemService;
    }

    /// <summary>
    /// Возвращает список статей расходов.
    /// </summary>
    /// <param name="categoryId">Фильтр по категории; если не задан — все категории.</param>
    /// <param name="includeInactive">Включать ли неактивные статьи; по умолчанию <c>false</c>.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Список статей с названиями категорий.</returns>
    /// <response code="200">Список статей успешно получен.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ExpenseItemResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ExpenseItemResponse>>> GetAllAsync(
        [FromQuery] Guid? categoryId,
        [FromQuery] bool includeInactive,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<ExpenseItemResponse> expenseItems = await _expenseItemService.GetAllAsync(
            categoryId,
            includeInactive,
            cancellationToken);

        return Ok(expenseItems);
    }

    /// <summary>
    /// Возвращает статью расходов по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор статьи.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Найденная статья расходов.</returns>
    /// <response code="200">Статья найдена.</response>
    /// <response code="404">Статья с указанным идентификатором не найдена.</response>
    [HttpGet("{id:guid}", Name = RouteNames.GetExpenseItemById)]
    [ProducesResponseType(typeof(ExpenseItemResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ExpenseItemResponse>> GetByIdAsync(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        ExpenseItemResponse expenseItem = await _expenseItemService.GetByIdAsync(id, cancellationToken);

        return Ok(expenseItem);
    }

    /// <summary>
    /// Создаёт новую статью расходов.
    /// </summary>
    /// <param name="request">Данные новой статьи.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Созданная статья и заголовок <c>Location</c> с её адресом.</returns>
    /// <response code="201">Статья создана.</response>
    /// <response code="400">Запрос не прошёл валидацию.</response>
    /// <response code="404">Категория не найдена.</response>
    /// <response code="409">Статья с таким названием в категории уже существует.</response>
    [HttpPost]
    [ProducesResponseType(typeof(ExpenseItemResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ExpenseItemResponse>> CreateAsync(
        [FromBody] CreateExpenseItemRequest request,
        CancellationToken cancellationToken)
    {
        ExpenseItemResponse created = await _expenseItemService.CreateAsync(request, cancellationToken);

        return CreatedAtRoute(RouteNames.GetExpenseItemById, new { id = created.Id }, created);
    }

    /// <summary>
    /// Изменяет существующую статью расходов.
    /// </summary>
    /// <param name="id">Идентификатор изменяемой статьи.</param>
    /// <param name="request">Новые значения полей статьи.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Обновлённая статья расходов.</returns>
    /// <response code="200">Статья изменена.</response>
    /// <response code="400">Запрос не прошёл валидацию.</response>
    /// <response code="404">Статья или категория не найдены.</response>
    /// <response code="409">Статья с таким названием в категории уже существует.</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ExpenseItemResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ExpenseItemResponse>> UpdateAsync(
        [FromRoute] Guid id,
        [FromBody] UpdateExpenseItemRequest request,
        CancellationToken cancellationToken)
    {
        ExpenseItemResponse updated = await _expenseItemService.UpdateAsync(id, request, cancellationToken);

        return Ok(updated);
    }

    /// <summary>
    /// Удаляет статью расходов.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой статьи.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Ответ без содержимого.</returns>
    /// <response code="204">Статья удалена.</response>
    /// <response code="404">Статья не найдена.</response>
    /// <response code="409">У статьи есть транзакции.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteAsync(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        await _expenseItemService.DeleteAsync(id, cancellationToken);

        return NoContent();
    }
}
