using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Infrastructure.Migrations
{
    public partial class UpdateTableVehicle_AddTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LineId",
                schema: "P",
                table: "Vehicles",
                newName: "ServiceId");

            migrationBuilder.RenameColumn(
                name: "Color",
                schema: "P",
                table: "Vehicles",
                newName: "SecondaryColor");

            migrationBuilder.AddColumn<string>(
                name: "ChassisNumber",
                schema: "P",
                table: "Vehicles",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "CodeFasecolda",
                schema: "P",
                table: "Vehicles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateEntry",
                schema: "P",
                table: "Vehicles",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "LineId1",
                schema: "P",
                table: "Vehicles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LineId2",
                schema: "P",
                table: "Vehicles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LineId3",
                schema: "P",
                table: "Vehicles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "MainColor",
                schema: "P",
                table: "Vehicles",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "OriginId",
                schema: "P",
                table: "Vehicles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Origins",
                schema: "P",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Origins", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Services",
                schema: "P",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Services", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_OriginId",
                schema: "P",
                table: "Vehicles",
                column: "OriginId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_ServiceId",
                schema: "P",
                table: "Vehicles",
                column: "ServiceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Vehicles_Origins_OriginId",
                schema: "P",
                table: "Vehicles",
                column: "OriginId",
                principalSchema: "P",
                principalTable: "Origins",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Vehicles_Services_ServiceId",
                schema: "P",
                table: "Vehicles",
                column: "ServiceId",
                principalSchema: "P",
                principalTable: "Services",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Vehicles_Origins_OriginId",
                schema: "P",
                table: "Vehicles");

            migrationBuilder.DropForeignKey(
                name: "FK_Vehicles_Services_ServiceId",
                schema: "P",
                table: "Vehicles");

            migrationBuilder.DropTable(
                name: "Origins",
                schema: "P");

            migrationBuilder.DropTable(
                name: "Services",
                schema: "P");

            migrationBuilder.DropIndex(
                name: "IX_Vehicles_OriginId",
                schema: "P",
                table: "Vehicles");

            migrationBuilder.DropIndex(
                name: "IX_Vehicles_ServiceId",
                schema: "P",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "ChassisNumber",
                schema: "P",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "CodeFasecolda",
                schema: "P",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "DateEntry",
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
                name: "LineId3",
                schema: "P",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "MainColor",
                schema: "P",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "OriginId",
                schema: "P",
                table: "Vehicles");

            migrationBuilder.RenameColumn(
                name: "ServiceId",
                schema: "P",
                table: "Vehicles",
                newName: "LineId");

            migrationBuilder.RenameColumn(
                name: "SecondaryColor",
                schema: "P",
                table: "Vehicles",
                newName: "Color");
        }
    }
}
