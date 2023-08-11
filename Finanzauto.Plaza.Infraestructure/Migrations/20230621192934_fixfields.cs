using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Infrastructure.Migrations
{
    public partial class fixfields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UlrMainImg",
                schema: "P",
                table: "Vehicles",
                newName: "UrlMainImg");

            migrationBuilder.RenameColumn(
                name: "Ulr360",
                schema: "P",
                table: "Vehicles",
                newName: "Url360");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UrlMainImg",
                schema: "P",
                table: "Vehicles",
                newName: "UlrMainImg");

            migrationBuilder.RenameColumn(
                name: "Url360",
                schema: "P",
                table: "Vehicles",
                newName: "Ulr360");
        }
    }
}
