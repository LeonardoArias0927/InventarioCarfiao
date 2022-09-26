using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Infrastructure.Migrations
{
    public partial class RemoveTermIdVehicle : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
               name: "FK_Vehicles_Terms_TermId",
               schema: "P",
               table: "Vehicles");

            migrationBuilder.DropIndex(
                name: "IX_Vehicles_TermId",
                schema: "P",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "TermId",
                schema: "P",
                table: "Vehicles");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
               name: "FK_Vehicles_Terms_TermId",
               schema: "P",
               table: "Vehicles");

            migrationBuilder.DropIndex(
                name: "IX_Vehicles_TermId",
                schema: "P",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "TermId",
                schema: "P",
                table: "Vehicles");
        }
    }
}
