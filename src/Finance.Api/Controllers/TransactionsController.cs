using Finance.Application.Common;
using Finance.Application.Transactions;
using Finance.Application.Transactions.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers;

/// <summary>
/// Операции над транзакциями расходов: список с фильтрами и пагинацией, чтение,
/// создание, изменение и удаление. Контроллер не содержит бизнес-логики.
/// </summary>
[ApiController]
[Route("api/transactions")]
[Tags("Транзакции расходов")]
public sealed class TransactionsController: ControllerBase
{
    private readonly ITransactionService _transactionService;

    /// <summary>
    /// Инициализирует контроллер транзакций.
    /// </summary>
    /// <param name="transactionService">Сервис транзакций расходов.</param>
    /// <exception cref="ArgumentNullException">Сервис не передан.</exception>
    public TransactionsController(ITransactionService transactionService)
    {
        ArgumentNullException.ThrowIfNull(transactionService);

        _transactionService = transactionService;
    }

    /// <summary>
    /// Возвращает страницу транзакций за всё время, за конкретный день или за месяц.
    /// </summary>
    /// <param name="query">
    /// Параметры фильтрации и пагинации: <c>date</c> (день, формат <c>yyyy-MM-dd</c>),
    /// <c>month</c> (месяц, формат <c>yyyy-MM</c>), <c>page</c>, <c>pageSize</c>.
    /// Параметры <c>date</c> и <c>month</c> взаимоисключающие.
    /// </param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Страница транзакций с общим количеством записей.</returns>
    /// <response code="200">Страница транзакций успешно получена.</response>
    /// <response code="400">Параметры фильтра или пагинации некорректны.</response>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<TransactionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<TransactionResponse>>> GetPagedAsync(
        [FromQuery] TransactionQuery query,
        CancellationToken cancellationToken)
    {
        PagedResult<TransactionResponse> page = await _transactionService.GetPagedAsync(query, cancellationToken);

        return Ok(page);
    }

    /// <summary>
    /// Возвращает транзакцию по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор транзакции.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Найденная транзакция.</returns>
    /// <response code="200">Транзакция найдена.</response>
    /// <response code="404">Транзакция с указанным идентификатором не найдена.</response>
    [HttpGet("{id:guid}", Name = RouteNames.GetTransactionById)]
    [ProducesResponseType(typeof(TransactionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TransactionResponse>> GetByIdAsync(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        TransactionResponse transaction = await _transactionService.GetByIdAsync(id, cancellationToken);

        return Ok(transaction);
    }

    /// <summary>
    /// Создаёт транзакцию расхода по активной статье.
    /// </summary>
    /// <param name="request">Данные новой транзакции.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Созданная транзакция и заголовок <c>Location</c> с её адресом.</returns>
    /// <response code="201">Транзакция создана.</response>
    /// <response code="400">Запрос не прошёл валидацию.</response>
    /// <response code="404">Статья расхода не найдена.</response>
    /// <response code="409">Статья неактивна или превышен дневной лимит 1 000 000 ₽.</response>
    [HttpPost]
    [ProducesResponseType(typeof(TransactionResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TransactionResponse>> CreateAsync(
        [FromBody] CreateTransactionRequest request,
        CancellationToken cancellationToken)
    {
        TransactionResponse created = await _transactionService.CreateAsync(request, cancellationToken);

        return CreatedAtRoute(RouteNames.GetTransactionById, new { id = created.Id }, created);
    }

    /// <summary>
    /// Изменяет существующую транзакцию расхода.
    /// </summary>
    /// <param name="id">Идентификатор изменяемой транзакции.</param>
    /// <param name="request">Новые значения полей транзакции.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Обновлённая транзакция.</returns>
    /// <response code="200">Транзакция изменена.</response>
    /// <response code="400">Запрос не прошёл валидацию.</response>
    /// <response code="404">Транзакция или статья расхода не найдены.</response>
    /// <response code="409">
    /// Статья транзакции неактивна и её нельзя менять, новая статья неактивна
    /// или превышен дневной лимит.
    /// </response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(TransactionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TransactionResponse>> UpdateAsync(
        [FromRoute] Guid id,
        [FromBody] UpdateTransactionRequest request,
        CancellationToken cancellationToken)
    {
        TransactionResponse updated = await _transactionService.UpdateAsync(id, request, cancellationToken);

        return Ok(updated);
    }

    /// <summary>
    /// Удаляет транзакцию расхода.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой транзакции.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Ответ без содержимого.</returns>
    /// <response code="204">Транзакция удалена.</response>
    /// <response code="404">Транзакция не найдена.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        await _transactionService.DeleteAsync(id, cancellationToken);

        return NoContent();
    }
}
