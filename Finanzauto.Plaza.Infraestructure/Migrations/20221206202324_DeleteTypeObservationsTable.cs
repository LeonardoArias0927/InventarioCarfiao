using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Infrastructure.Migrations
{
    public partial class DeleteTypeObservationsTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Observations_TypeObservations_TypeObservationId",
                schema: "P",
                table: "Observations");

            migrationBuilder.DropTable(
                name: "TypeObservations",
                schema: "P");

            migrationBuilder.DropIndex(
                name: "IX_Observations_TypeObservationId",
                schema: "P",
                table: "Observations");

            migrationBuilder.DropColumn(
                name: "TypeObservationId",
                schema: "P",
                table: "Observations");

            migrationBuilder.AlterColumn<string>(
                name: "Value",
                schema: "P",
                table: "Observations",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Value",
                schema: "P",
                table: "Observations",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "TypeObservationId",
                schema: "P",
                table: "Observations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "TypeObservations",
                schema: "P",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TypeObservations", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Observations_TypeObservationId",
                schema: "P",
                table: "Observations",
                column: "TypeObservationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Observations_TypeObservations_TypeObservationId",
                schema: "P",
                table: "Observations",
                column: "TypeObservationId",
                principalSchema: "P",
                principalTable: "TypeObservations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
