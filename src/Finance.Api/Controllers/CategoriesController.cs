using Finance.Application.Categories;
using Finance.Application.Categories.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Api.Controllers;

/// <summary>
/// Операции над категориями расходов: список, чтение, создание, изменение и удаление.
/// Контроллер не содержит бизнес-логики — только вызовы <see cref="ICategoryService"/>.
/// </summary>
[ApiController]
[Route("api/categories")]
[Tags("Категории расходов")]
public sealed class CategoriesController: ControllerBase
{
    private readonly ICategoryService _categoryService;

    /// <summary>
    /// Инициализирует контроллер категорий.
    /// </summary>
    /// <param name="categoryService">Сервис категорий расходов.</param>
    /// <exception cref="ArgumentNullException">Сервис не передан.</exception>
    public CategoriesController(ICategoryService categoryService)
    {
        ArgumentNullException.ThrowIfNull(categoryService);

        _categoryService = categoryService;
    }

    /// <summary>
    /// Возвращает список категорий расходов.
    /// </summary>
    /// <param name="includeInactive">Включать ли неактивные категории; по умолчанию <c>false</c>.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Список категорий, отсортированный по названию.</returns>
    /// <response code="200">Список категорий успешно получен.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CategoryResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CategoryResponse>>> GetAllAsync(
        [FromQuery] bool includeInactive,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<CategoryResponse> categories = await _categoryService.GetAllAsync(
            includeInactive,
            cancellationToken);

        return Ok(categories);
    }

    /// <summary>
    /// Возвращает категорию по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор категории.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Найденная категория.</returns>
    /// <response code="200">Категория найдена.</response>
    /// <response code="404">Категория с указанным идентификатором не найдена.</response>
    [HttpGet("{id:guid}", Name = RouteNames.GetCategoryById)]
    [ProducesResponseType(typeof(CategoryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoryResponse>> GetByIdAsync(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        CategoryResponse category = await _categoryService.GetByIdAsync(id, cancellationToken);

        return Ok(category);
    }

    /// <summary>
    /// Создаёт новую категорию расходов.
    /// </summary>
    /// <param name="request">Данные новой категории.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Созданная категория и заголовок <c>Location</c> с её адресом.</returns>
    /// <response code="201">Категория создана.</response>
    /// <response code="400">Запрос не прошёл валидацию.</response>
    /// <response code="409">Категория с таким названием уже существует.</response>
    [HttpPost]
    [ProducesResponseType(typeof(CategoryResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoryResponse>> CreateAsync(
        [FromBody] CreateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        CategoryResponse created = await _categoryService.CreateAsync(request, cancellationToken);

        return CreatedAtRoute(RouteNames.GetCategoryById, new { id = created.Id }, created);
    }

    /// <summary>
    /// Изменяет существующую категорию расходов.
    /// </summary>
    /// <param name="id">Идентификатор изменяемой категории.</param>
    /// <param name="request">Новые значения полей категории.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Обновлённая категория.</returns>
    /// <response code="200">Категория изменена.</response>
    /// <response code="400">Запрос не прошёл валидацию.</response>
    /// <response code="404">Категория не найдена.</response>
    /// <response code="409">Категория с таким названием уже существует.</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(CategoryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoryResponse>> UpdateAsync(
        [FromRoute] Guid id,
        [FromBody] UpdateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        CategoryResponse updated = await _categoryService.UpdateAsync(id, request, cancellationToken);

        return Ok(updated);
    }

    /// <summary>
    /// Удаляет категорию расходов.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой категории.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Ответ без содержимого.</returns>
    /// <response code="204">Категория удалена.</response>
    /// <response code="404">Категория не найдена.</response>
    /// <response code="409">У категории есть статьи расходов.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteAsync(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        await _categoryService.DeleteAsync(id, cancellationToken);

        return NoContent();
    }
}
