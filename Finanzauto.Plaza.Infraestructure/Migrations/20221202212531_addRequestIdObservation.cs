using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Infrastructure.Migrations
{
    public partial class addRequestIdObservation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DetailRequestId",
                schema: "P",
                table: "Observations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DetalRequestId",
                schema: "P",
                table: "Observations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Observations_DetailRequestId",
                schema: "P",
                table: "Observations",
                column: "DetailRequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_Observations_DetailRequests_DetailRequestId",
                schema: "P",
                table: "Observations",
                column: "DetailRequestId",
                principalSchema: "P",
                principalTable: "DetailRequests",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Observations_DetailRequests_DetailRequestId",
                schema: "P",
                table: "Observations");

            migrationBuilder.DropIndex(
                name: "IX_Observations_DetailRequestId",
                schema: "P",
                table: "Observations");

            migrationBuilder.DropColumn(
                name: "DetailRequestId",
                schema: "P",
                table: "Observations");

            migrationBuilder.DropColumn(
                name: "DetalRequestId",
                schema: "P",
                table: "Observations");
        }
    }
}
