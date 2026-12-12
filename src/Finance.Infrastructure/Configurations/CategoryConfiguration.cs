using Finance.Domain.Constants;
using Finance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Infrastructure.Configurations;

/// <summary>
/// Конфигурация сущности <see cref="Category"/>: таблица, ограничения полей и уникальный индекс.
/// </summary>
internal sealed class CategoryConfiguration: IEntityTypeConfiguration<Category>
{
    /// <summary>
    /// Настраивает отображение категории расходов на таблицу <c>Categories</c>.
    /// </summary>
    /// <param name="builder">Построитель конфигурации сущности.</param>
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("Categories");

        builder.HasKey(category => category.Id);

        // COLLATE NOCASE обеспечивает уникальность названия без учёта регистра средствами SQLite.
        builder.Property(category => category.Name)
            .IsRequired()
            .HasMaxLength(FinanceLimits.MaxNameLength)
            .UseCollation("NOCASE");

        builder.HasIndex(category => category.Name).IsUnique();

        // SQLite хранит decimal как TEXT без потери точности; точность (18,2) заявлена в модели
        // и дополнительно проверяется инвариантом домена.
        builder.Property(category => category.MonthlyBudget).HasPrecision(18, 2);

        builder.Property(category => category.IsActive).IsRequired();
    }
}
