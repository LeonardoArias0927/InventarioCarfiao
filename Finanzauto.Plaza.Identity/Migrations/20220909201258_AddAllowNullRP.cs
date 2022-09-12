using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Identity.Migrations
{
    public partial class AddAllowNullRP : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ResetToken",
                schema: "SIS",
                table: "PasswordRecoveries",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Roles",
                keyColumn: "Id",
                keyValue: "2AFAAFDE-163C-4380-9705-507EEE6E66CA",
                column: "ConcurrencyStamp",
                value: "b1aa3a3b-6042-454a-9141-51d62f3a4bc1");

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Roles",
                keyColumn: "Id",
                keyValue: "A5BEDA3F-DA46-4909-8425-99D569F1171B",
                column: "ConcurrencyStamp",
                value: "81ff887a-dc5d-43ff-8366-0e67f9e8fd21");

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Users",
                keyColumn: "Id",
                keyValue: "8113E511-2B51-43A6-AE54-87FEE00C9546",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "580ad2ce-8f26-4bfa-8be9-aee00ec12ee6", "AQAAAAEAACcQAAAAEOpfl4pOjtOwwYroG9CEJiNT9VJtMst3rA3Ith50rIhNu2RSmsGozA4v477RpfjmUg==", "0aaba8a6-14c5-4c9c-a115-3b521272070a" });

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Users",
                keyColumn: "Id",
                keyValue: "F9225B41-479A-4FF5-B06D-8FAD2C322094",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "12392ec3-b11b-498e-8242-84a4821bfccc", "AQAAAAEAACcQAAAAEHQlK5lwlqPXv+16Qi5hLuDeA1YaH16OsB+2kkqudhQcC8OCgLv4rgpMxx+eCnF1OQ==", "6a7024a2-db3a-4a63-b91a-19de3797a4cc" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ResetToken",
                schema: "SIS",
                table: "PasswordRecoveries",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Roles",
                keyColumn: "Id",
                keyValue: "2AFAAFDE-163C-4380-9705-507EEE6E66CA",
                column: "ConcurrencyStamp",
                value: "fc6cc04f-3ba1-4a15-b55f-1ed0a22fa11b");

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Roles",
                keyColumn: "Id",
                keyValue: "A5BEDA3F-DA46-4909-8425-99D569F1171B",
                column: "ConcurrencyStamp",
                value: "e899601c-f73b-4b60-b41b-c03fefa31523");

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Users",
                keyColumn: "Id",
                keyValue: "8113E511-2B51-43A6-AE54-87FEE00C9546",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "46e83e48-6f1d-4542-a7ae-c1ad4e38eec9", "AQAAAAEAACcQAAAAEO7Xt/FCw/GObZrgBnWfXtJsgHsAEycxbpjsOZTIPygGOjBms8TItk3qmjj2i1vhLA==", "5115e64d-ee30-4666-99a2-29681cd2acd7" });

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Users",
                keyColumn: "Id",
                keyValue: "F9225B41-479A-4FF5-B06D-8FAD2C322094",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "1e2641df-16a8-4e54-b636-6aa12ed3db5f", "AQAAAAEAACcQAAAAEMCSu1VFO+B7I3Fgpw4CzryqbhcpQYS7vM+Y8nYM8HK6fzNxI3Wj/2p6sPasZvBERA==", "7e6e9e5d-b34a-489e-aa58-3aba63614b92" });
        }
    }
}
