using Finance.Domain.Constants;
using Finance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Infrastructure.Configurations;

/// <summary>
/// Конфигурация сущности <see cref="Transaction"/>: точность суммы, индексы по дате и статье,
/// запрет каскадного удаления.
/// </summary>
internal sealed class TransactionConfiguration: IEntityTypeConfiguration<Transaction>
{
    /// <summary>
    /// Настраивает отображение транзакции на таблицу <c>Transactions</c>.
    /// </summary>
    /// <param name="builder">Построитель конфигурации сущности.</param>
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("Transactions");

        builder.HasKey(transaction => transaction.Id);

        builder.Property(transaction => transaction.Date).IsRequired();

        builder.Property(transaction => transaction.Amount)
            .HasPrecision(18, FinanceLimits.MoneyScale)
            .IsRequired();

        builder.Property(transaction => transaction.Comment)
            .HasMaxLength(FinanceLimits.MaxCommentLength);

        builder.HasIndex(transaction => transaction.Date);
        builder.HasIndex(transaction => transaction.ExpenseItemId);

        // Restrict запрещает удаление статьи, у которой есть транзакции: API вернёт 409 Conflict.
        builder.HasOne(transaction => transaction.ExpenseItem)
            .WithMany(expenseItem => expenseItem.Transactions)
            .HasForeignKey(transaction => transaction.ExpenseItemId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
    }
}
