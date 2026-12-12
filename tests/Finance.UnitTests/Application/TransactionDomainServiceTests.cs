using Finance.Application.Transactions;
using Finance.Domain.Entities;
using Finance.Domain.Exceptions;
using Finance.UnitTests.Fakes;

namespace Finance.UnitTests.Application;

/// <summary>
/// Тесты бизнес-правил транзакций: дневной лимит 1 000 000 ₽, активность статьи
/// и запрет смены статьи у «замороженной» транзакции.
/// </summary>
public sealed class TransactionDomainServiceTests
{
    private static readonly DateOnly TestDate = new(2026, 12, 7);

    [Fact]
    public async Task EnsureDailyLimitIsNotExceededAsync_TotalEqualsLimit_DoesNotThrow()
    {
        var repository = new FakeTransactionRepository { DailyTotal = 999_900m };
        var service = new TransactionDomainService(repository);

        await service.EnsureDailyLimitIsNotExceededAsync(TestDate, 100m, null, CancellationToken.None);
    }

    [Fact]
    public async Task EnsureDailyLimitIsNotExceededAsync_ExceedsLimitByOneKopeck_ThrowsConflictException()
    {
        var repository = new FakeTransactionRepository { DailyTotal = 999_900m };
        var service = new TransactionDomainService(repository);

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.EnsureDailyLimitIsNotExceededAsync(TestDate, 100.01m, null, CancellationToken.None));
    }

    [Fact]
    public async Task EnsureDailyLimitIsNotExceededAsync_UpdatingTransaction_PassesExcludedTransactionId()
    {
        var transactionId = Guid.NewGuid();
        var repository = new FakeTransactionRepository { DailyTotal = 999_999m };
        var service = new TransactionDomainService(repository);

        await service.EnsureDailyLimitIsNotExceededAsync(TestDate, 1m, transactionId, CancellationToken.None);

        Assert.Equal(TestDate, repository.LastRequestedDate);
        Assert.Equal(transactionId, repository.LastExcludedTransactionId);
    }

    [Fact]
    public void EnsureExpenseItemIsActive_InactiveExpenseItem_ThrowsConflictException()
    {
        var expenseItem = new ExpenseItem("Отпуск", Guid.NewGuid(), isActive: false);

        Assert.Throws<ConflictException>(() => TransactionDomainService.EnsureExpenseItemIsActive(expenseItem));
    }

    [Fact]
    public void EnsureExpenseItemIsActive_ActiveExpenseItem_DoesNotThrow()
    {
        var expenseItem = new ExpenseItem("Продукты", Guid.NewGuid(), isActive: true);

        TransactionDomainService.EnsureExpenseItemIsActive(expenseItem);
    }

    [Fact]
    public void EnsureExpenseItemChangeIsAllowed_InactiveCurrentItemAndNewItem_ThrowsConflictException()
    {
        var categoryId = Guid.NewGuid();
        var currentExpenseItem = new ExpenseItem("Отпуск", categoryId, isActive: false);
        var requestedExpenseItem = new ExpenseItem("Продукты", categoryId, isActive: true);

        Assert.Throws<ConflictException>(() =>
            TransactionDomainService.EnsureExpenseItemChangeIsAllowed(currentExpenseItem, requestedExpenseItem));
    }

    [Fact]
    public void EnsureExpenseItemChangeIsAllowed_InactiveCurrentItemUnchanged_DoesNotThrow()
    {
        var categoryId = Guid.NewGuid();
        var currentExpenseItem = new ExpenseItem("Отпуск", categoryId, isActive: false);

        TransactionDomainService.EnsureExpenseItemChangeIsAllowed(currentExpenseItem, currentExpenseItem);
    }

    [Fact]
    public void EnsureExpenseItemChangeIsAllowed_InactiveRequestedItem_ThrowsConflictException()
    {
        var categoryId = Guid.NewGuid();
        var currentExpenseItem = new ExpenseItem("Продукты", categoryId, isActive: true);
        var requestedExpenseItem = new ExpenseItem("Отпуск", categoryId, isActive: false);

        Assert.Throws<ConflictException>(() =>
            TransactionDomainService.EnsureExpenseItemChangeIsAllowed(currentExpenseItem, requestedExpenseItem));
    }

    [Fact]
    public void EnsureExpenseItemChangeIsAllowed_ActiveItems_DoesNotThrow()
    {
        var categoryId = Guid.NewGuid();
        var currentExpenseItem = new ExpenseItem("Продукты", categoryId, isActive: true);
        var requestedExpenseItem = new ExpenseItem("Кафе", categoryId, isActive: true);

        TransactionDomainService.EnsureExpenseItemChangeIsAllowed(currentExpenseItem, requestedExpenseItem);
    }
}
