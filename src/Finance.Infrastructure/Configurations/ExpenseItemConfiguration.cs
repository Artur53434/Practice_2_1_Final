using Finance.Domain.Constants;
using Finance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Infrastructure.Configurations;

/// <summary>
/// Конфигурация сущности <see cref="ExpenseItem"/>: связь с категорией и уникальность
/// названия внутри категории.
/// </summary>
internal sealed class ExpenseItemConfiguration: IEntityTypeConfiguration<ExpenseItem>
{
    /// <summary>
    /// Настраивает отображение статьи расходов на таблицу <c>ExpenseItems</c>.
    /// </summary>
    /// <param name="builder">Построитель конфигурации сущности.</param>
    public void Configure(EntityTypeBuilder<ExpenseItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("ExpenseItems");

        builder.HasKey(expenseItem => expenseItem.Id);

        builder.Property(expenseItem => expenseItem.Name)
            .IsRequired()
            .HasMaxLength(FinanceLimits.MaxNameLength)
            .UseCollation("NOCASE");

        // Уникальность названия проверяется в рамках категории.
        builder.HasIndex(expenseItem => new { expenseItem.CategoryId, expenseItem.Name }).IsUnique();

        builder.Property(expenseItem => expenseItem.IsActive).IsRequired();

        // Restrict запрещает удаление категории, у которой есть статьи: API вернёт 409 Conflict.
        builder.HasOne(expenseItem => expenseItem.Category)
            .WithMany(category => category.ExpenseItems)
            .HasForeignKey(expenseItem => expenseItem.CategoryId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
    }
}
