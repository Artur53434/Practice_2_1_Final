using Finance.Domain.Exceptions;
using Finance.Domain.Rules;

namespace Finance.Domain.Entities;

/// <summary>
/// Статья расходов: уточняет категорию трат (например, «Продукты» внутри категории «Питание»).
/// Признак активности статьи определяет, можно ли выбирать её при создании транзакции.
/// </summary>
public sealed class ExpenseItem
{
    /// <summary>
    /// Конструктор для Entity Framework Core: создаёт пустой экземпляр,
    /// значения свойств восстанавливаются материализатором.
    /// </summary>
    private ExpenseItem()
    {
        Name = string.Empty;
    }

    /// <summary>
    /// Создаёт новую статью расходов.
    /// </summary>
    /// <param name="name">Название статьи, от 1 до 100 символов; уникально внутри категории.</param>
    /// <param name="categoryId">Идентификатор категории, к которой относится статья.</param>
    /// <param name="isActive">Признак того, что статья используется в текущий момент.</param>
    /// <exception cref="ValidationException">Название некорректно или не задана категория.</exception>
    public ExpenseItem(string name, Guid categoryId, bool isActive)
    {
        Id = Guid.NewGuid();
        Name = NameRules.Normalize(name, "статьи расхода", nameof(Name));
        CategoryId = GuidRules.EnsureNotEmpty(
            categoryId,
            nameof(CategoryId),
            "Необходимо указать категорию статьи расхода.");
        IsActive = isActive;
    }

    /// <summary>
    /// Уникальный идентификатор статьи расходов.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Название статьи (1–100 символов, уникально в рамках категории).
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Идентификатор категории, к которой относится статья.
    /// </summary>
    public Guid CategoryId { get; private set; }

    /// <summary>
    /// Навигационное свойство категории; заполняется EF Core при необходимости.
    /// </summary>
    public Category? Category { get; private set; }

    /// <summary>
    /// Признак активности: только активную статью можно выбрать при создании транзакции.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Транзакции, относящиеся к статье. Коллекция нужна EF Core для навигации
    /// и для проверки запрета удаления статьи с транзакциями.
    /// </summary>
    public ICollection<Transaction> Transactions { get; private set; } = new List<Transaction>();

    /// <summary>
    /// Изменяет название, категорию и признак активности статьи.
    /// </summary>
    /// <param name="name">Новое название статьи, от 1 до 100 символов.</param>
    /// <param name="categoryId">Идентификатор новой категории статьи.</param>
    /// <param name="isActive">Новый признак активности статьи.</param>
    /// <exception cref="ValidationException">Название некорректно или не задана категория.</exception>
    public void Update(string name, Guid categoryId, bool isActive)
    {
        Name = NameRules.Normalize(name, "статьи расхода", nameof(Name));
        CategoryId = GuidRules.EnsureNotEmpty(
            categoryId,
            nameof(CategoryId),
            "Необходимо указать категорию статьи расхода.");
        IsActive = isActive;
    }
}
