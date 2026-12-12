using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Infrastructure.Migrations;

/// <summary>
/// Начальная миграция: создаёт таблицы <c>Categories</c>, <c>ExpenseItems</c> и <c>Transactions</c>
/// вместе с уникальными индексами и ограничениями внешних ключей.
/// </summary>
public partial class InitialCreate: Migration
{
    /// <summary>
    /// Применяет миграцию: создаёт таблицы, индексы и связи между ними.
    /// </summary>
    /// <param name="migrationBuilder">Построитель операций миграции.</param>
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Categories",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false, collation: "NOCASE"),
                MonthlyBudget = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Categories", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ExpenseItems",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false, collation: "NOCASE"),
                CategoryId = table.Column<Guid>(type: "TEXT", nullable: false),
                IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ExpenseItems", x => x.Id);
                table.ForeignKey(
                    name: "FK_ExpenseItems_Categories_CategoryId",
                    column: x => x.CategoryId,
                    principalTable: "Categories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Transactions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                Date = table.Column<DateOnly>(type: "TEXT", nullable: false),
                Amount = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                Comment = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                ExpenseItemId = table.Column<Guid>(type: "TEXT", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Transactions", x => x.Id);
                table.ForeignKey(
                    name: "FK_Transactions_ExpenseItems_ExpenseItemId",
                    column: x => x.ExpenseItemId,
                    principalTable: "ExpenseItems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Categories_Name",
            table: "Categories",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ExpenseItems_CategoryId_Name",
            table: "ExpenseItems",
            columns: new[] { "CategoryId", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Transactions_Date",
            table: "Transactions",
            column: "Date");

        migrationBuilder.CreateIndex(
            name: "IX_Transactions_ExpenseItemId",
            table: "Transactions",
            column: "ExpenseItemId");
    }

    /// <summary>
    /// Откатывает миграцию: удаляет таблицы в порядке, обратном созданию.
    /// </summary>
    /// <param name="migrationBuilder">Построитель операций миграции.</param>
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Transactions");

        migrationBuilder.DropTable(
            name: "ExpenseItems");

        migrationBuilder.DropTable(
            name: "Categories");
    }
}
