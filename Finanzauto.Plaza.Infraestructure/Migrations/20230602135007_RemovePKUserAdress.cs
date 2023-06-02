using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Infrastructure.Migrations
{
    public partial class RemovePKUserAdress : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Alerts",
                schema: "P",
                table: "Alerts");

            migrationBuilder.AlterColumn<string>(
                name: "UserAddresseeId",
                schema: "P",
                table: "Alerts",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            //migrationBuilder.AddPrimaryKey(
            //    name: "PK_Alerts",
            //    schema: "P",
            //    table: "Alerts",
            //    columns: new[] { "UserSenderId", "RequestId" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Alerts",
                schema: "P",
                table: "Alerts");

            migrationBuilder.AlterColumn<string>(
                name: "UserAddresseeId",
                schema: "P",
                table: "Alerts",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Alerts",
                schema: "P",
                table: "Alerts",
                columns: new[] { "UserSenderId", "RequestId", "UserAddresseeId" });
        }
    }
}
