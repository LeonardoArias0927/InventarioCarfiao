using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Infrastructure.Migrations
{
    public partial class Initial2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ColserautoVehicles",
                schema: "P",
                table: "ColserautoVehicles");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                schema: "P",
                table: "ColserautoVehicles",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ColserautoVehicles",
                schema: "P",
                table: "ColserautoVehicles",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_ColserautoVehicles_ColserautoId",
                schema: "P",
                table: "ColserautoVehicles",
                column: "ColserautoId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ColserautoVehicles",
                schema: "P",
                table: "ColserautoVehicles");

            migrationBuilder.DropIndex(
                name: "IX_ColserautoVehicles_ColserautoId",
                schema: "P",
                table: "ColserautoVehicles");

            migrationBuilder.DropColumn(
                name: "Id",
                schema: "P",
                table: "ColserautoVehicles");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ColserautoVehicles",
                schema: "P",
                table: "ColserautoVehicles",
                columns: new[] { "ColserautoId", "VehicleId" });
        }
    }
}
