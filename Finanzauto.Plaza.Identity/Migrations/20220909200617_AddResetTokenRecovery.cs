using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Identity.Migrations
{
    public partial class AddResetTokenRecovery : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Status",
                schema: "SIS",
                table: "PasswordRecoveries",
                newName: "IsUsed");

            migrationBuilder.RenameColumn(
                name: "OldPassword",
                schema: "SIS",
                table: "PasswordRecoveries",
                newName: "ResetToken");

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

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ResetToken",
                schema: "SIS",
                table: "PasswordRecoveries",
                newName: "OldPassword");

            migrationBuilder.RenameColumn(
                name: "IsUsed",
                schema: "SIS",
                table: "PasswordRecoveries",
                newName: "Status");

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Roles",
                keyColumn: "Id",
                keyValue: "2AFAAFDE-163C-4380-9705-507EEE6E66CA",
                column: "ConcurrencyStamp",
                value: "32ef9cb5-6722-42bc-b042-f77e2b70ba74");

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Roles",
                keyColumn: "Id",
                keyValue: "A5BEDA3F-DA46-4909-8425-99D569F1171B",
                column: "ConcurrencyStamp",
                value: "edc19f78-cbf1-40cd-93f6-9be3e74a0418");

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Users",
                keyColumn: "Id",
                keyValue: "8113E511-2B51-43A6-AE54-87FEE00C9546",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "4a998508-e2e3-4177-acc5-78a380e70239", "AQAAAAEAACcQAAAAEOaybHXSo07fpVC3MbotzBFfx/+LZZ9K3/ojVlJawDBEw8rkZUZca0LWswEu57YfjQ==", "85abf819-4307-485b-b3ad-7f1eed2dca48" });

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Users",
                keyColumn: "Id",
                keyValue: "F9225B41-479A-4FF5-B06D-8FAD2C322094",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "1fd06f82-0ece-4eee-8f3e-990cea8f09a7", "AQAAAAEAACcQAAAAEHhmOPvOGn0dRkm/jaYujGUKycEq9oh4y5ZHzRFsIowj7q3Qf1BQ8bmoBUUTrOfv4Q==", "ed573df4-fbf8-4a06-bfd8-133c022265d0" });
        }
    }
}
