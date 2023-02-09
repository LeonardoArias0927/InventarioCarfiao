using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Infrastructure.Migrations
{
    public partial class AddTableDetailRequestTax : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Percent",
                schema: "P",
                table: "Taxes",
                newName: "Value");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Value",
                schema: "P",
                table: "Taxes",
                newName: "Percent");
        }
    }
}
