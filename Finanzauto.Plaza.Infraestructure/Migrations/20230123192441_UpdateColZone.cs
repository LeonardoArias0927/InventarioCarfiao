using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Infrastructure.Migrations
{
    public partial class UpdateColZone : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Zona",
                schema: "P",
                table: "Cities",
                newName: "Zone");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Zone",
                schema: "P",
                table: "Cities",
                newName: "Zona");
        }
    }
}
