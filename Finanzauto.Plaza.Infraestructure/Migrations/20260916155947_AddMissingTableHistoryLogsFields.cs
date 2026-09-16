using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Infrastructure.Migrations
{
    public partial class AddMissingTableHistoryLogsFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LicensePlate",
                schema: "P",
                table: "HistoryLogs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "VehicleId",
                schema: "P",
                table: "HistoryLogs",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_HistoryLogs_VehicleId",
                schema: "P",
                table: "HistoryLogs",
                column: "VehicleId");

            migrationBuilder.AddForeignKey(
                name: "FK_HistoryLogs_Vehicles_VehicleId",
                schema: "P",
                table: "HistoryLogs",
                column: "VehicleId",
                principalSchema: "P",
                principalTable: "Vehicles",
                principalColumn: "VehicleId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HistoryLogs_Vehicles_VehicleId",
                schema: "P",
                table: "HistoryLogs");

            migrationBuilder.DropIndex(
                name: "IX_HistoryLogs_VehicleId",
                schema: "P",
                table: "HistoryLogs");

            migrationBuilder.DropColumn(
                name: "LicensePlate",
                schema: "P",
                table: "HistoryLogs");

            migrationBuilder.DropColumn(
                name: "VehicleId",
                schema: "P",
                table: "HistoryLogs");
        }
    }
}
