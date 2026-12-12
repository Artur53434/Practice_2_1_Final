using Finance.Domain.Constants;
using Finance.Domain.Exceptions;
using Finance.Domain.Rules;

namespace Finance.Domain.Entities;

/// <summary>
/// Категория расходов: верхний уровень классификации трат.
/// Хранит месячный бюджет и признак участия в текущем бюджетировании.
/// </summary>
public sealed class Category
{
    /// <summary>
    /// Конструктор для Entity Framework Core: создаёт пустой экземпляр,
    /// значения свойств восстанавливаются материализатором.
    /// </summary>
    private Category()
    {
        Name = string.Empty;
    }

    /// <summary>
    /// Создаёт новую категорию расходов.
    /// </summary>
    /// <param name="name">Название категории, от 1 до 100 символов; уникально без учёта регистра.</param>
    /// <param name="monthlyBudget">Месячный бюджет категории в рублях, не может быть отрицательным.</param>
    /// <param name="isActive">Признак участия категории в текущем бюджетировании.</param>
    /// <exception cref="ValidationException">Название или бюджет не соответствуют ограничениям.</exception>
    public Category(string name, decimal monthlyBudget, bool isActive)
    {
        Id = Guid.NewGuid();
        Name = NameRules.Normalize(name, "категории", nameof(Name));
        MonthlyBudget = ValidateMonthlyBudget(monthlyBudget);
        IsActive = isActive;
    }

    /// <summary>
    /// Уникальный идентификатор категории.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Название категории (1–100 символов, уникально без учёта регистра).
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Месячный бюджет категории в рублях; хранится с точностью два знака после запятой.
    /// </summary>
    public decimal MonthlyBudget { get; private set; }

    /// <summary>
    /// Признак активности: участвует ли категория в текущем бюджетировании.
    /// На выбор статьи расхода при создании транзакции этот признак не влияет.
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// Статьи расходов, относящиеся к категории. Коллекция нужна EF Core для навигации
    /// и для проверки запрета удаления категории со статьями.
    /// </summary>
    public ICollection<ExpenseItem> ExpenseItems { get; private set; } = new List<ExpenseItem>();

    /// <summary>
    /// Изменяет название, месячный бюджет и признак активности категории.
    /// </summary>
    /// <param name="name">Новое название категории, от 1 до 100 символов.</param>
    /// <param name="monthlyBudget">Новый месячный бюджет в рублях, не может быть отрицательным.</param>
    /// <param name="isActive">Новый признак участия в бюджетировании.</param>
    /// <exception cref="ValidationException">Название или бюджет не соответствуют ограничениям.</exception>
    public void Update(string name, decimal monthlyBudget, bool isActive)
    {
        Name = NameRules.Normalize(name, "категории", nameof(Name));
        MonthlyBudget = ValidateMonthlyBudget(monthlyBudget);
        IsActive = isActive;
    }

    /// <summary>
    /// Проверяет корректность месячного бюджета.
    /// </summary>
    /// <param name="monthlyBudget">Проверяемая сумма в рублях.</param>
    /// <returns>Бюджет без изменений, если он корректен.</returns>
    /// <exception cref="ValidationException">Бюджет отрицательный или имеет больше двух знаков после запятой.</exception>
    private static decimal ValidateMonthlyBudget(decimal monthlyBudget)
    {
        if (monthlyBudget < 0m)
        {
            throw ValidationException.ForField(
                nameof(MonthlyBudget),
                "Месячный бюджет категории не может быть отрицательным.");
        }

        if (!MoneyRules.HasMoneyScale(monthlyBudget))
        {
            throw ValidationException.ForField(
                nameof(MonthlyBudget),
                $"Месячный бюджет допускает не более {FinanceLimits.MoneyScale} знаков после запятой.");
        }

        return monthlyBudget;
    }
}
