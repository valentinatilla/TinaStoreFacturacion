using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TinaStore.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCashBalanceRealtime : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "CashBaselineAmount",
                table: "StoreSettings",
                type: "TEXT",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "CashBaselineDateUtc",
                table: "StoreSettings",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsInitialPayment",
                table: "Payments",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "StoreSettings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CashBaselineAmount", "CashBaselineDateUtc" },
                values: new object[] { 215175m, new DateTime(2026, 9, 1, 16, 9, 16, 0, DateTimeKind.Utc) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CashBaselineAmount",
                table: "StoreSettings");

            migrationBuilder.DropColumn(
                name: "CashBaselineDateUtc",
                table: "StoreSettings");

            migrationBuilder.DropColumn(
                name: "IsInitialPayment",
                table: "Payments");
        }
    }
}
