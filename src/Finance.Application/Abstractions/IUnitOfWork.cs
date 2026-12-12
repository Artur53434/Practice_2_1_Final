namespace Finance.Application.Abstractions;

/// <summary>
/// Единица работы: фиксирует изменения, накопленные репозиториями в рамках одного сценария.
/// Позволяет сервисам выполнять несколько операций записи атомарно.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>
    /// Сохраняет все изменения, отслеживаемые контекстом данных.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Количество затронутых записей.</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
