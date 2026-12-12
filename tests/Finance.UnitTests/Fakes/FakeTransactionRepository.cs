using Finance.Application.Abstractions;
using Finance.Application.Common;
using Finance.Domain.Entities;

namespace Finance.UnitTests.Fakes;

/// <summary>
/// Управляемая заглушка репозитория транзакций для unit-тестов бизнес-правил.
/// Позволяет задать итог дня и проверить, какие параметры передал доменный сервис.
/// </summary>
public sealed class FakeTransactionRepository: ITransactionRepository
{
    /// <summary>
    /// Итог дня, который вернёт репозиторий при запросе суммы.
    /// </summary>
    public decimal DailyTotal { get; set; }

    /// <summary>
    /// Дата, переданная в последний вызов подсчёта итога дня.
    /// </summary>
    public DateOnly? LastRequestedDate { get; private set; }

    /// <summary>
    /// Идентификатор транзакции, исключённой из последнего подсчёта итога дня.
    /// </summary>
    public Guid? LastExcludedTransactionId { get; private set; }

    /// <summary>
    /// Транзакции, переданные в метод добавления.
    /// </summary>
    public List<Transaction> AddedTransactions { get; } = [];

    /// <summary>
    /// Транзакции, переданные в метод удаления.
    /// </summary>
    public List<Transaction> RemovedTransactions { get; } = [];

    /// <summary>
    /// Возвращает заранее заданный итог дня и запоминает параметры вызова.
    /// </summary>
    /// <param name="date">Дата, за которую запрашивается итог.</param>
    /// <param name="excludedTransactionId">Транзакция, исключаемая из подсчёта.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Заданный итог дня.</returns>
    public Task<decimal> GetDailyTotalAsync(
        DateOnly date,
        Guid? excludedTransactionId,
        CancellationToken cancellationToken)
    {
        LastRequestedDate = date;
        LastExcludedTransactionId = excludedTransactionId;

        return Task.FromResult(DailyTotal);
    }

    /// <summary>
    /// Возвращает пустую страницу: пагинация в unit-тестах правил не используется.
    /// </summary>
    /// <param name="fromDate">Начало периода.</param>
    /// <param name="toDate">Конец периода.</param>
    /// <param name="page">Номер страницы.</param>
    /// <param name="pageSize">Размер страницы.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Пустая страница транзакций.</returns>
    public Task<PagedResult<Transaction>> GetPagedAsync(
        DateOnly? fromDate,
        DateOnly? toDate,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(new PagedResult<Transaction>([], page, pageSize, 0));
    }

    /// <summary>
    /// Возвращает <c>null</c>: загрузка транзакции по идентификатору в этих тестах не требуется.
    /// </summary>
    /// <param name="id">Идентификатор транзакции.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Всегда <c>null</c>.</returns>
    public Task<Transaction?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return Task.FromResult<Transaction?>(null);
    }

    /// <summary>
    /// Запоминает добавленную транзакцию.
    /// </summary>
    /// <param name="transaction">Добавляемая транзакция.</param>
    public void Add(Transaction transaction)
    {
        AddedTransactions.Add(transaction);
    }

    /// <summary>
    /// Запоминает удаляемую транзакцию.
    /// </summary>
    /// <param name="transaction">Удаляемая транзакция.</param>
    public void Remove(Transaction transaction)
    {
        RemovedTransactions.Add(transaction);
    }
}
