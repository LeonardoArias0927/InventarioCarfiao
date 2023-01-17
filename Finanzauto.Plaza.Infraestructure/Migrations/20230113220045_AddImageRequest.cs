using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Infrastructure.Migrations
{
    public partial class AddImageRequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Images_Vehicles_VehicleId",
                schema: "P",
                table: "Images");

            migrationBuilder.AlterColumn<Guid>(
                name: "VehicleId",
                schema: "P",
                table: "Images",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<int>(
                name: "DetailRequestId",
                schema: "P",
                table: "Images",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Images_DetailRequestId",
                schema: "P",
                table: "Images",
                column: "DetailRequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_Images_DetailRequests_DetailRequestId",
                schema: "P",
                table: "Images",
                column: "DetailRequestId",
                principalSchema: "P",
                principalTable: "DetailRequests",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Images_Vehicles_VehicleId",
                schema: "P",
                table: "Images",
                column: "VehicleId",
                principalSchema: "P",
                principalTable: "Vehicles",
                principalColumn: "VehicleId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Images_DetailRequests_DetailRequestId",
                schema: "P",
                table: "Images");

            migrationBuilder.DropForeignKey(
                name: "FK_Images_Vehicles_VehicleId",
                schema: "P",
                table: "Images");

            migrationBuilder.DropIndex(
                name: "IX_Images_DetailRequestId",
                schema: "P",
                table: "Images");

            migrationBuilder.DropColumn(
                name: "DetailRequestId",
                schema: "P",
                table: "Images");

            migrationBuilder.AlterColumn<Guid>(
                name: "VehicleId",
                schema: "P",
                table: "Images",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Images_Vehicles_VehicleId",
                schema: "P",
                table: "Images",
                column: "VehicleId",
                principalSchema: "P",
                principalTable: "Vehicles",
                principalColumn: "VehicleId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
