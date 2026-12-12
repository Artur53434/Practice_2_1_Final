using Finance.Domain.Constants;
using Finance.Domain.Exceptions;
using Finance.Domain.Rules;

namespace Finance.Domain.Entities;

/// <summary>
/// Расходная операция (факт расхода) по конкретной статье за календарный день.
/// </summary>
public sealed class Transaction
{
    /// <summary>
    /// Конструктор для Entity Framework Core: создаёт пустой экземпляр,
    /// значения свойств восстанавливаются материализатором.
    /// </summary>
    private Transaction()
    {
    }

    /// <summary>
    /// Создаёт новую транзакцию расхода.
    /// </summary>
    /// <param name="date">Дата транзакции без времени.</param>
    /// <param name="amount">Сумма расхода в рублях, строго больше нуля, не более двух знаков после запятой.</param>
    /// <param name="comment">Комментарий длиной до 200 символов; допускается <c>null</c>.</param>
    /// <param name="expenseItemId">Идентификатор статьи расхода, к которой относится операция.</param>
    /// <exception cref="ValidationException">Сумма, дата, комментарий или статья некорректны.</exception>
    public Transaction(DateOnly date, decimal amount, string? comment, Guid expenseItemId)
    {
        Id = Guid.NewGuid();
        Date = ValidateDate(date);
        Amount = ValidateAmount(amount);
        Comment = NormalizeComment(comment);
        ExpenseItemId = GuidRules.EnsureNotEmpty(
            expenseItemId,
            nameof(ExpenseItemId),
            "Необходимо указать статью расхода.");
    }

    /// <summary>
    /// Уникальный идентификатор транзакции.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Дата транзакции без времени; используется для суточного лимита и календаря.
    /// </summary>
    public DateOnly Date { get; private set; }

    /// <summary>
    /// Сумма расхода в рублях (точность <c>decimal(18,2)</c>), строго больше нуля.
    /// </summary>
    public decimal Amount { get; private set; }

    /// <summary>
    /// Комментарий к транзакции длиной до 200 символов; <c>null</c>, если комментарий не задан.
    /// </summary>
    public string? Comment { get; private set; }

    /// <summary>
    /// Идентификатор статьи расхода, к которой относится транзакция.
    /// </summary>
    public Guid ExpenseItemId { get; private set; }

    /// <summary>
    /// Навигационное свойство статьи расхода; заполняется EF Core при необходимости.
    /// </summary>
    public ExpenseItem? ExpenseItem { get; private set; }

    /// <summary>
    /// Изменяет дату, сумму, комментарий и статью транзакции.
    /// Правило «замороженной» статьи (нельзя менять статью, если она стала неактивной)
    /// проверяется в доменном сервисе до вызова этого метода, чтобы правило жило в одном месте.
    /// </summary>
    /// <param name="date">Новая дата транзакции без времени.</param>
    /// <param name="amount">Новая сумма расхода в рублях, строго больше нуля.</param>
    /// <param name="comment">Новый комментарий длиной до 200 символов; допускается <c>null</c>.</param>
    /// <param name="expenseItemId">Новый идентификатор статьи расхода.</param>
    /// <exception cref="ValidationException">Сумма, дата, комментарий или статья некорректны.</exception>
    public void Update(DateOnly date, decimal amount, string? comment, Guid expenseItemId)
    {
        Date = ValidateDate(date);
        Amount = ValidateAmount(amount);
        Comment = NormalizeComment(comment);
        ExpenseItemId = GuidRules.EnsureNotEmpty(
            expenseItemId,
            nameof(ExpenseItemId),
            "Необходимо указать статью расхода.");
    }

    /// <summary>
    /// Проверяет, что дата транзакции задана.
    /// </summary>
    /// <param name="date">Проверяемая дата.</param>
    /// <returns>Дата без изменений.</returns>
    /// <exception cref="ValidationException">Дата не задана.</exception>
    private static DateOnly ValidateDate(DateOnly date)
    {
        if (date == default)
        {
            throw ValidationException.ForField(
                nameof(Date),
                "Дата транзакции обязательна для заполнения.");
        }

        return date;
    }

    /// <summary>
    /// Проверяет корректность суммы расхода.
    /// </summary>
    /// <param name="amount">Проверяемая сумма в рублях.</param>
    /// <returns>Сумма без изменений.</returns>
    /// <exception cref="ValidationException">
    /// Сумма не положительна или содержит больше двух знаков после запятой.
    /// </exception>
    private static decimal ValidateAmount(decimal amount)
    {
        if (amount <= 0m)
        {
            throw ValidationException.ForField(
                nameof(Amount),
                "Сумма транзакции должна быть положительной.");
        }

        // Округление не применяем: сумма с «лишними» знаками — это ошибка ввода, а не повод менять данные.
        if (!MoneyRules.HasMoneyScale(amount))
        {
            throw ValidationException.ForField(
                nameof(Amount),
                $"Сумма транзакции допускает не более {FinanceLimits.MoneyScale} знаков после запятой.");
        }

        return amount;
    }

    /// <summary>
    /// Проверяет и нормализует комментарий.
    /// </summary>
    /// <param name="comment">Исходный комментарий; допускается <c>null</c>.</param>
    /// <returns>Комментарий без обрамляющих пробелов либо <c>null</c>, если он пустой.</returns>
    /// <exception cref="ValidationException">Комментарий длиннее 200 символов.</exception>
    private static string? NormalizeComment(string? comment)
    {
        if (string.IsNullOrWhiteSpace(comment))
        {
            return null;
        }

        string normalized = comment.Trim();

        if (normalized.Length > FinanceLimits.MaxCommentLength)
        {
            throw ValidationException.ForField(
                nameof(Comment),
                $"Комментарий не должен превышать {FinanceLimits.MaxCommentLength} символов.");
        }

        return normalized;
    }

}
