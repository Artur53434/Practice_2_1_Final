using Finance.Application.Common;
using Finance.Application.Transactions.DTO;

namespace Finance.Application.Transactions;

/// <summary>
/// Сценарии работы с транзакциями расходов: чтение с фильтрами и пагинацией,
/// создание, изменение и удаление.
/// </summary>
public interface ITransactionService
{
    /// <summary>
    /// Возвращает страницу транзакций за всё время, за конкретный день или за месяц.
    /// </summary>
    /// <param name="query">Параметры фильтрации и пагинации.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Страница транзакций с метаданными пагинации.</returns>
    /// <exception cref="Finance.Domain.Exceptions.ValidationException">
    /// Параметры фильтра или пагинации некорректны.
    /// </exception>
    Task<PagedResult<TransactionResponse>> GetPagedAsync(
        TransactionQuery query,
        CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает транзакцию по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор транзакции.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>DTO транзакции.</returns>
    /// <exception cref="Finance.Domain.Exceptions.NotFoundException">Транзакция не найдена.</exception>
    Task<TransactionResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Создаёт транзакцию расхода.
    /// </summary>
    /// <param name="request">Данные новой транзакции.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>DTO созданной транзакции.</returns>
    /// <exception cref="Finance.Domain.Exceptions.ValidationException">Данные не прошли валидацию.</exception>
    /// <exception cref="Finance.Domain.Exceptions.NotFoundException">Статья расхода не найдена.</exception>
    /// <exception cref="Finance.Domain.Exceptions.ConflictException">
    /// Статья неактивна или превышен дневной лимит.
    /// </exception>
    Task<TransactionResponse> CreateAsync(
        CreateTransactionRequest request,
        CancellationToken cancellationToken);

    /// <summary>
    /// Изменяет транзакцию расхода.
    /// </summary>
    /// <param name="id">Идентификатор изменяемой транзакции.</param>
    /// <param name="request">Новые значения полей транзакции.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>DTO обновлённой транзакции.</returns>
    /// <exception cref="Finance.Domain.Exceptions.ValidationException">Данные не прошли валидацию.</exception>
    /// <exception cref="Finance.Domain.Exceptions.NotFoundException">Транзакция или статья не найдены.</exception>
    /// <exception cref="Finance.Domain.Exceptions.ConflictException">
    /// Статья «заморожена», новая статья неактивна или превышен дневной лимит.
    /// </exception>
    Task<TransactionResponse> UpdateAsync(
        Guid id,
        UpdateTransactionRequest request,
        CancellationToken cancellationToken);

    /// <summary>
    /// Удаляет транзакцию расхода.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой транзакции.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Задача, завершающаяся после удаления.</returns>
    /// <exception cref="Finance.Domain.Exceptions.NotFoundException">Транзакция не найдена.</exception>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
