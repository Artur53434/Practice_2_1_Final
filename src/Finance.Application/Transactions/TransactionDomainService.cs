using Finance.Application.Abstractions;
using Finance.Domain.Constants;
using Finance.Domain.Entities;
using Finance.Domain.Exceptions;

namespace Finance.Application.Transactions;

/// <summary>
/// Доменный сервис правил транзакций: единственное место проверки дневного лимита,
/// активности статьи при создании и «заморозки» статьи при изменении.
/// </summary>
public sealed class TransactionDomainService
{
    private readonly ITransactionRepository _transactionRepository;

    /// <summary>
    /// Инициализирует сервис правил транзакций.
    /// </summary>
    /// <param name="transactionRepository">Репозиторий транзакций, нужный для подсчёта итога дня.</param>
    /// <exception cref="ArgumentNullException">Репозиторий не передан.</exception>
    public TransactionDomainService(ITransactionRepository transactionRepository)
    {
        ArgumentNullException.ThrowIfNull(transactionRepository);

        _transactionRepository = transactionRepository;
    }

    /// <summary>
    /// Проверяет, что сумма всех транзакций дня с учётом новой суммы не превышает
    /// <see cref="FinanceLimits.DailyLimit"/>. Ровно лимит считается допустимым.
    /// </summary>
    /// <param name="date">Дата, за которую проверяется лимит.</param>
    /// <param name="amount">Новая или изменённая сумма расхода в рублях.</param>
    /// <param name="excludedTransactionId">
    /// Транзакция, исключаемая из подсчёта (при обновлении — сама изменяемая транзакция),
    /// либо <c>null</c> при создании.
    /// </param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача, завершающаяся, если лимит не нарушен.</returns>
    /// <exception cref="ConflictException">Дневной лимит будет превышен.</exception>
    public async Task EnsureDailyLimitIsNotExceededAsync(
        DateOnly date,
        decimal amount,
        Guid? excludedTransactionId,
        CancellationToken cancellationToken)
    {
        decimal dayTotal = await _transactionRepository.GetDailyTotalAsync(date, excludedTransactionId, cancellationToken);
        decimal totalWithNewAmount = dayTotal + amount;

        if (totalWithNewAmount > FinanceLimits.DailyLimit)
        {
            throw new ConflictException(
                $"Суммарные траты за {date:yyyy-MM-dd} не могут превышать {FinanceLimits.DailyLimit:N2} ₽. "
                + $"Уже учтено {dayTotal:N2} ₽, с новой суммой {amount:N2} ₽ итог составил бы "
                + $"{totalWithNewAmount:N2} ₽.");
        }
    }

    /// <summary>
    /// Проверяет, что для новой транзакции выбрана активная статья расхода.
    /// </summary>
    /// <param name="expenseItem">Статья, которую пытаются указать в транзакции.</param>
    /// <exception cref="ArgumentNullException">Статья не передана.</exception>
    /// <exception cref="ConflictException">Статья неактивна.</exception>
    public static void EnsureExpenseItemIsActive(ExpenseItem expenseItem)
    {
        ArgumentNullException.ThrowIfNull(expenseItem);

        if (!expenseItem.IsActive)
        {
            throw new ConflictException(
                $"Статья расхода «{expenseItem.Name}» неактивна: создавать по ней транзакции запрещено.");
        }
    }

    /// <summary>
    /// Проверяет допустимость смены статьи у существующей транзакции.
    /// Если текущая статья стала неактивной, менять статью запрещено; при смене статьи
    /// новая статья должна быть активной.
    /// </summary>
    /// <param name="currentExpenseItem">Статья, указанная в транзакции сейчас.</param>
    /// <param name="requestedExpenseItem">Статья из запроса на изменение.</param>
    /// <exception cref="ArgumentNullException">Любая из статей не передана.</exception>
    /// <exception cref="ConflictException">Смена статьи недопустима.</exception>
    public static void EnsureExpenseItemChangeIsAllowed(
        ExpenseItem currentExpenseItem,
        ExpenseItem requestedExpenseItem)
    {
        ArgumentNullException.ThrowIfNull(currentExpenseItem);
        ArgumentNullException.ThrowIfNull(requestedExpenseItem);

        if (currentExpenseItem.Id == requestedExpenseItem.Id)
        {
            // Статья не меняется: редактировать остальные поля у «замороженной» транзакции разрешено.
            return;
        }

        if (!currentExpenseItem.IsActive)
        {
            throw new ConflictException(
                $"Статья «{currentExpenseItem.Name}» неактивна: менять статью у такой транзакции запрещено, "
                + "остальные поля изменять можно.");
        }

        if (!requestedExpenseItem.IsActive)
        {
            throw new ConflictException(
                $"Статья «{requestedExpenseItem.Name}» неактивна: выбирать её при изменении транзакции нельзя.");
        }
    }
}
