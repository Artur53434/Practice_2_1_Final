namespace Finance.Application.Analytics.DTO;

/// <summary>
/// Разбивка трат одного дня по категориям.
/// </summary>
/// <param name="Date">Анализируемый день.</param>
/// <param name="TotalAmount">Сумма всех категорий; <c>0</c>, если за день трат не было.</param>
/// <param name="Categories">
/// Категории, по которым были транзакции, отсортированные по убыванию суммы.
/// Список пуст, если за день трат не было.
/// </param>
public sealed record CategoryBreakdownResponse(
    DateOnly Date,
    decimal TotalAmount,
    IReadOnlyList<CategoryAmountResponse> Categories);
