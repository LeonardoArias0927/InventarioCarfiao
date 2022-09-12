using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Infrastructure.Migrations
{
    public partial class AddTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Offices_City_CityId",
                schema: "P",
                table: "Offices");

            migrationBuilder.DropPrimaryKey(
                name: "PK_City",
                schema: "P",
                table: "City");

            migrationBuilder.RenameTable(
                name: "City",
                schema: "P",
                newName: "Cities",
                newSchema: "P");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Cities",
                schema: "P",
                table: "Cities",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Configurations",
                schema: "P",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Configurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Images",
                schema: "P",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VehicleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    TypeFile = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false),
                    Route = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Images", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Images_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalSchema: "P",
                        principalTable: "Vehicles",
                        principalColumn: "VehicleId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Images_VehicleId",
                schema: "P",
                table: "Images",
                column: "VehicleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Offices_Cities_CityId",
                schema: "P",
                table: "Offices",
                column: "CityId",
                principalSchema: "P",
                principalTable: "Cities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Offices_Cities_CityId",
                schema: "P",
                table: "Offices");

            migrationBuilder.DropTable(
                name: "Configurations",
                schema: "P");

            migrationBuilder.DropTable(
                name: "Images",
                schema: "P");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Cities",
                schema: "P",
                table: "Cities");

            migrationBuilder.RenameTable(
                name: "Cities",
                schema: "P",
                newName: "City",
                newSchema: "P");

            migrationBuilder.AddPrimaryKey(
                name: "PK_City",
                schema: "P",
                table: "City",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Offices_City_CityId",
                schema: "P",
                table: "Offices",
                column: "CityId",
                principalSchema: "P",
                principalTable: "City",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
