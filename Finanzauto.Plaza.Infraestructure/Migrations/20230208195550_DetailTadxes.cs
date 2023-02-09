using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Infrastructure.Migrations
{
    public partial class DetailTadxes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IVA",
                schema: "P",
                table: "Request");

            migrationBuilder.DropColumn(
                name: "Subtotal",
                schema: "P",
                table: "Request");

            migrationBuilder.CreateTable(
                name: "DetailRequestTaxes",
                schema: "P",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DetailRequestId = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetailRequestTaxes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DetailRequestTaxes_DetailRequests_DetailRequestId",
                        column: x => x.DetailRequestId,
                        principalSchema: "P",
                        principalTable: "DetailRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DetailRequestTaxes_DetailRequestId",
                schema: "P",
                table: "DetailRequestTaxes",
                column: "DetailRequestId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DetailRequestTaxes",
                schema: "P");

            migrationBuilder.AddColumn<decimal>(
                name: "IVA",
                schema: "P",
                table: "Request",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Subtotal",
                schema: "P",
                table: "Request",
                type: "decimal(18,2)",
                nullable: true);
        }
    }
}
