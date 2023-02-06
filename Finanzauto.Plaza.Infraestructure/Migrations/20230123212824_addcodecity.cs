using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Infrastructure.Migrations
{
    public partial class addcodecity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_Vehicles_Cities_CityId",
            //    schema: "P",
            //    table: "Vehicles");

            //migrationBuilder.DropColumn(
            //   name: "CityId",
            //   schema: "P",
            //   table: "Vehicles");

            migrationBuilder.AddColumn<string>(
                name: "CityCode",
                schema: "P",
                table: "Vehicles",
                type: "nvarchar(15)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "P",
                table: "Cities",
                type: "nvarchar(15)",
                nullable: false,
                defaultValue: "");

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Vehicles_Cities_CityId",
                schema: "P",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "CityCode",
                schema: "P",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "P",
                table: "Cities");

            migrationBuilder.AlterColumn<int>(
                name: "CityId",
                schema: "P",
                table: "Vehicles",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Vehicles_Cities_CityId",
                schema: "P",
                table: "Vehicles",
                column: "CityId",
                principalSchema: "P",
                principalTable: "Cities",
                principalColumn: "Id");
        }
    }
}
