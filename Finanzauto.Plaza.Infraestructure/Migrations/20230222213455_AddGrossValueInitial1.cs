using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Infrastructure.Migrations
{
    public partial class AddGrossValueInitial1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "GrossValueIni",
                schema: "P",
                table: "Vehicles",
                newName: "GrossValueInitial");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "GrossValueInitial",
                schema: "P",
                table: "Vehicles",
                newName: "GrossValueIni");
        }
    }
}
