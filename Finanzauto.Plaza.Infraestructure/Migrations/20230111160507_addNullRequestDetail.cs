using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Infrastructure.Migrations
{
    public partial class addNullRequestDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_DetailRequests_TypeEstimates_TypeEstimateId",
            //    schema: "P",
            //    table: "DetailRequests");

            migrationBuilder.AlterColumn<int>(
                name: "TypeEstimateId",
                schema: "P",
                table: "DetailRequests",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_DetailRequests_TypeEstimates_TypeEstimateId",
                schema: "P",
                table: "DetailRequests",
                column: "TypeEstimateId",
                principalSchema: "P",
                principalTable: "TypeEstimates",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_DetailRequests_TypeEstimates_TypeEstimateId",
            //    schema: "P",
            //    table: "DetailRequests");

            //migrationBuilder.AlterColumn<int>(
            //    name: "TypeEstimateId",
            //    schema: "P",
            //    table: "DetailRequests",
            //    type: "int",
            //    nullable: false,
            //    defaultValue: 0,
            //    oldClrType: typeof(int),
            //    oldType: "int",
            //    oldNullable: true);

            //migrationBuilder.AddForeignKey(
            //    name: "FK_DetailRequests_TypeEstimates_TypeEstimateId",
            //    schema: "P",
            //    table: "DetailRequests",
            //    column: "TypeEstimateId",
            //    principalSchema: "P",
            //    principalTable: "TypeEstimates",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Cascade);
        }
    }
}
