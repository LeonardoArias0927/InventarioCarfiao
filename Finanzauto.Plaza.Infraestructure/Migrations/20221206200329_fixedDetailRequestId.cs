using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Infrastructure.Migrations
{
    public partial class fixedDetailRequestId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DetalRequestId",
                schema: "P",
                table: "Observations");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DetalRequestId",
                schema: "P",
                table: "Observations",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
