using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Infrastructure.Migrations
{
    public partial class AlterTableVehicle_Terms : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Line1",
                schema: "P",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "Line3",
                schema: "P",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "LineId1",
                schema: "P",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "LineId2",
                schema: "P",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "Name",
                schema: "P",
                table: "Terms");

            migrationBuilder.DropColumn(
                name: "NumDays",
                schema: "P",
                table: "Terms");

            migrationBuilder.RenameColumn(
                name: "LineId3",
                schema: "P",
                table: "Vehicles",
                newName: "LineId");

            migrationBuilder.RenameColumn(
                name: "Line2",
                schema: "P",
                table: "Vehicles",
                newName: "Line");

            migrationBuilder.AddColumn<int>(
                name: "TermId",
                schema: "P",
                table: "Vehicles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NumMonths",
                schema: "P",
                table: "Terms",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "P",
                table: "Conditions",
                type: "nvarchar(1)",
                maxLength: 1,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_TermId",
                schema: "P",
                table: "Vehicles",
                column: "TermId");

            migrationBuilder.AddForeignKey(
                name: "FK_Vehicles_Terms_TermId",
                schema: "P",
                table: "Vehicles",
                column: "TermId",
                principalSchema: "P",
                principalTable: "Terms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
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

            migrationBuilder.DropColumn(
                name: "NumMonths",
                schema: "P",
                table: "Terms");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "P",
                table: "Conditions");

            migrationBuilder.RenameColumn(
                name: "LineId",
                schema: "P",
                table: "Vehicles",
                newName: "LineId3");

            migrationBuilder.RenameColumn(
                name: "Line",
                schema: "P",
                table: "Vehicles",
                newName: "Line2");

            migrationBuilder.AddColumn<string>(
                name: "Line1",
                schema: "P",
                table: "Vehicles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Line3",
                schema: "P",
                table: "Vehicles",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LineId1",
                schema: "P",
                table: "Vehicles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LineId2",
                schema: "P",
                table: "Vehicles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                schema: "P",
                table: "Terms",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "NumDays",
                schema: "P",
                table: "Terms",
                type: "int",
                nullable: true);
        }
    }
}
