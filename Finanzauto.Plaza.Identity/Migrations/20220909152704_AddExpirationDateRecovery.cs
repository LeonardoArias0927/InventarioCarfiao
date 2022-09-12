using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Identity.Migrations
{
    public partial class AddExpirationDateRecovery : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ExpirationDate",
                schema: "SIS",
                table: "PasswordRecoveries",
                type: "datetime2",
                nullable: true);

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

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExpirationDate",
                schema: "SIS",
                table: "PasswordRecoveries");

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Roles",
                keyColumn: "Id",
                keyValue: "2AFAAFDE-163C-4380-9705-507EEE6E66CA",
                column: "ConcurrencyStamp",
                value: "d87661cc-229a-4929-8ab6-84ec79848d01");

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Roles",
                keyColumn: "Id",
                keyValue: "A5BEDA3F-DA46-4909-8425-99D569F1171B",
                column: "ConcurrencyStamp",
                value: "c6573bce-ac8b-4a2d-8975-b1cbc12ec363");

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Users",
                keyColumn: "Id",
                keyValue: "8113E511-2B51-43A6-AE54-87FEE00C9546",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "42a3c57a-653f-4b3d-bb9d-3b8c94e99578", "AQAAAAEAACcQAAAAEHESl7S5uVwCDnC6/Y2huDdLTq7ybIB1OXts/7ekskrraF+Q6JFuv1hfU+hpEPtZIA==", "fa5d6c81-2f76-4d95-9e1e-8c7c7947b905" });

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Users",
                keyColumn: "Id",
                keyValue: "F9225B41-479A-4FF5-B06D-8FAD2C322094",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "a9a749a2-2990-4461-bf43-65954a9bd5bd", "AQAAAAEAACcQAAAAECgnMSyBUrpKRRXc9eyD/5Lbt2idhApyoACxoj6vnNqmv9MXcPxOGJpHiAy0F5jd+w==", "2033bb93-4b62-4378-8677-cde492248b94" });
        }
    }
}
