using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Infrastructure.Migrations
{
    public partial class AlterValueTax : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Value",
                schema: "P",
                table: "Taxes");

            migrationBuilder.AddColumn<decimal>(
                name: "DefaultValue",
                schema: "P",
                table: "Taxes",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MaxValue",
                schema: "P",
                table: "Taxes",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MinValue",
                schema: "P",
                table: "Taxes",
                type: "decimal(18,2)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DefaultValue",
                schema: "P",
                table: "Taxes");

            migrationBuilder.DropColumn(
                name: "MaxValue",
                schema: "P",
                table: "Taxes");

            migrationBuilder.DropColumn(
                name: "MinValue",
                schema: "P",
                table: "Taxes");

            migrationBuilder.AddColumn<decimal>(
                name: "Value",
                schema: "P",
                table: "Taxes",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
