using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Infrastructure.Migrations
{
    public partial class AddPercentInsuranceCityIdVH : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "AddPercentInsuranceVH",
                schema: "P",
                table: "Vehicles",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CityId",
                schema: "P",
                table: "Vehicles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Zona",
                schema: "P",
                table: "Cities",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Rates",
                schema: "P",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClassId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModelMin = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModelMax = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Zone = table.Column<int>(type: "int", nullable: false),
                    Percent = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rates", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_CityId",
                schema: "P",
                table: "Vehicles",
                column: "CityId");

            migrationBuilder.AddForeignKey(
                name: "FK_Vehicles_Cities_CityId",
                schema: "P",
                table: "Vehicles",
                column: "CityId",
                principalSchema: "P",
                principalTable: "Cities",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Vehicles_Cities_CityId",
                schema: "P",
                table: "Vehicles");

            migrationBuilder.DropTable(
                name: "Rates",
                schema: "P");

            migrationBuilder.DropIndex(
                name: "IX_Vehicles_CityId",
                schema: "P",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "AddPercentInsuranceVH",
                schema: "P",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "CityId",
                schema: "P",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "Zona",
                schema: "P",
                table: "Cities");
        }
    }
}
