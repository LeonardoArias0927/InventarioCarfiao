using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Infrastructure.Migrations
{
    public partial class AddTaxIdDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TaxId",
                schema: "P",
                table: "DetailRequestTaxes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_DetailRequestTaxes_TaxId",
                schema: "P",
                table: "DetailRequestTaxes",
                column: "TaxId");

            migrationBuilder.AddForeignKey(
                name: "FK_DetailRequestTaxes_Taxes_TaxId",
                schema: "P",
                table: "DetailRequestTaxes",
                column: "TaxId",
                principalSchema: "P",
                principalTable: "Taxes",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_DetailRequestTaxes_Taxes_TaxId",
            //    schema: "P",
            //    table: "DetailRequestTaxes");

            //migrationBuilder.DropIndex(
            //    name: "IX_DetailRequestTaxes_TaxId",
            //    schema: "P",
            //    table: "DetailRequestTaxes");

            //migrationBuilder.DropColumn(
            //    name: "TaxId",
            //    schema: "P",
            //    table: "DetailRequestTaxes");
        }
    }
}
