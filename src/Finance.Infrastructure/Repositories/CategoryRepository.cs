using Finance.Application.Abstractions;
using Finance.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Repositories;

/// <summary>
/// Репозиторий категорий расходов на EF Core.
/// </summary>
public sealed class CategoryRepository: ICategoryRepository
{
    private readonly FinanceDbContext _context;

    /// <summary>
    /// Инициализирует репозиторий контекстом данных.
    /// </summary>
    /// <param name="context">Контекст данных EF Core.</param>
    /// <exception cref="ArgumentNullException">Контекст не передан.</exception>
    public CategoryRepository(FinanceDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        _context = context;
    }

    /// <summary>
    /// Возвращает список категорий.
    /// </summary>
    /// <param name="includeInactive">Включать ли неактивные категории.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Категории, отсортированные по названию.</returns>
    public async Task<IReadOnlyList<Category>> GetAllAsync(bool includeInactive, CancellationToken cancellationToken)
    {
        IQueryable<Category> query = _context.Categories.AsNoTracking();

        if (!includeInactive)
        {
            query = query.Where(category => category.IsActive);
        }

        return await query
            .OrderBy(category => category.Name)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Возвращает категорию по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор категории.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Категория либо <c>null</c>, если запись не найдена.</returns>
    public async Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Categories.FirstOrDefaultAsync(category => category.Id == id, cancellationToken);
    }

    /// <summary>
    /// Проверяет, существует ли категория с таким названием (без учёта регистра).
    /// </summary>
    /// <param name="name">Проверяемое название.</param>
    /// <param name="excludeId">Идентификатор категории, исключаемой из проверки.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns><c>true</c>, если категория с таким названием уже есть.</returns>
    public async Task<bool> ExistsWithNameAsync(string name, Guid? excludeId, CancellationToken cancellationToken)
    {
        // Коллация SQLite NOCASE сворачивает только латиницу, поэтому для кириллических
        // названий сравнение в SQL («Продукты» = «ПРОДУКТЫ») даёт false. Забираем имена
        // и сравниваем в памяти без учёта регистра — это единственный надёжный способ.
        List<string> existingNames = await _context.Categories
            .AsNoTracking()
            .Where(category => excludeId == null || category.Id != excludeId)
            .Select(category => category.Name)
            .ToListAsync(cancellationToken);

        return existingNames.Any(existing => string.Equals(existing, name, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Проверяет, есть ли у категории статьи расходов.
    /// </summary>
    /// <param name="categoryId">Идентификатор категории.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns><c>true</c>, если у категории есть хотя бы одна статья.</returns>
    public async Task<bool> HasExpenseItemsAsync(Guid categoryId, CancellationToken cancellationToken)
    {
        return await _context.ExpenseItems
            .AsNoTracking()
            .AnyAsync(expenseItem => expenseItem.CategoryId == categoryId, cancellationToken);
    }

    /// <summary>
    /// Добавляет категорию в контекст данных.
    /// </summary>
    /// <param name="category">Созданная категория.</param>
    public void Add(Category category)
    {
        ArgumentNullException.ThrowIfNull(category);

        _context.Categories.Add(category);
    }

    /// <summary>
    /// Помечает категорию на удаление.
    /// </summary>
    /// <param name="category">Удаляемая категория.</param>
    public void Remove(Category category)
    {
        ArgumentNullException.ThrowIfNull(category);

        _context.Categories.Remove(category);
    }
}
