using Finance.Application.Common;
using Finance.Domain.Entities;

namespace Finance.Application.Abstractions;

/// <summary>
/// Доступ к транзакциям расходов. Реализация работает через Entity Framework Core.
/// </summary>
public interface ITransactionRepository
{
    /// <summary>
    /// Возвращает страницу транзакций в заданном диапазоне дат.
    /// </summary>
    /// <param name="fromDate">Начало диапазона включительно; <c>null</c> — без нижней границы.</param>
    /// <param name="toDate">Конец диапазона включительно; <c>null</c> — без верхней границы.</param>
    /// <param name="page">Номер страницы, начиная с 1.</param>
    /// <param name="pageSize">Размер страницы.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Страница транзакций с загруженной статьёй и её категорией, отсортированная по дате и сумме.</returns>
    Task<PagedResult<Transaction>> GetPagedAsync(
        DateOnly? fromDate,
        DateOnly? toDate,
        int page,
        int pageSize,
        CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает транзакцию по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор транзакции.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Транзакция с загруженной статьёй и категорией либо <c>null</c>, если запись не найдена.</returns>
    Task<Transaction?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Считает суммарную сумму трат за конкретный день.
    /// </summary>
    /// <param name="date">Дата, за которую считается итог.</param>
    /// <param name="excludedTransactionId">
    /// Транзакция, которую нужно исключить из подсчёта (при обновлении суммы),
    /// либо <c>null</c>, если исключать нечего.
    /// </param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Суммарная сумма всех транзакций дня в рублях.</returns>
    Task<decimal> GetDailyTotalAsync(DateOnly date, Guid? excludedTransactionId, CancellationToken cancellationToken);

    /// <summary>
    /// Добавляет транзакцию в контекст данных.
    /// </summary>
    /// <param name="transaction">Созданная транзакция.</param>
    void Add(Transaction transaction);

    /// <summary>
    /// Помечает транзакцию на удаление.
    /// </summary>
    /// <param name="transaction">Удаляемая транзакция.</param>
    void Remove(Transaction transaction);
}
