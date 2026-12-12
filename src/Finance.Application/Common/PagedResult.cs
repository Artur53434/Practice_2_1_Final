namespace Finance.Application.Common;

/// <summary>
/// Страница результатов с метаданными пагинации. Используется в ответах списков,
/// где объём данных требует постраничной выдачи.
/// </summary>
/// <typeparam name="T">Тип элементов страницы.</typeparam>
/// <param name="Items">Элементы текущей страницы.</param>
/// <param name="Page">Номер страницы, начиная с 1.</param>
/// <param name="PageSize">Запрошенный размер страницы.</param>
/// <param name="TotalCount">Общее количество записей, удовлетворяющих фильтру.</param>
public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);
