using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Infrastructure.Migrations
{
    public partial class AddTractionVehicle : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "LicencePlatePair",
                schema: "P",
                table: "Vehicles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "TypeTractionId",
                schema: "P",
                table: "Vehicles",
                type: "int",
                nullable: true,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "TypeTractions",
                schema: "P",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TypeTractions", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_TypeTractionId",
                schema: "P",
                table: "Vehicles",
                column: "TypeTractionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Vehicles_TypeTractions_TypeTractionId",
                schema: "P",
                table: "Vehicles",
                column: "TypeTractionId",
                principalSchema: "P",
                principalTable: "TypeTractions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Vehicles_TypeTractions_TypeTractionId",
                schema: "P",
                table: "Vehicles");

            migrationBuilder.DropTable(
                name: "TypeTractions",
                schema: "P");

            migrationBuilder.DropIndex(
                name: "IX_Vehicles_TypeTractionId",
                schema: "P",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "LicencePlatePair",
                schema: "P",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "TypeTractionId",
                schema: "P",
                table: "Vehicles");
        }
    }
}
