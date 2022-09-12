using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Identity.Migrations
{
    public partial class AddRecoveryPassword : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PasswordRecovery",
                schema: "SIS",
                columns: table => new
                {
                    RecoveryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    OldPassword = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PasswordRecovery", x => x.RecoveryId);
                });

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Roles",
                keyColumn: "Id",
                keyValue: "2AFAAFDE-163C-4380-9705-507EEE6E66CA",
                column: "ConcurrencyStamp",
                value: "a0e990bb-1eef-4444-be43-dfe281318322");

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Roles",
                keyColumn: "Id",
                keyValue: "A5BEDA3F-DA46-4909-8425-99D569F1171B",
                column: "ConcurrencyStamp",
                value: "6447a18d-5dc2-4387-b41a-ec2b317e2eaa");

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Users",
                keyColumn: "Id",
                keyValue: "8113E511-2B51-43A6-AE54-87FEE00C9546",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "1b536f69-bafd-4f1c-97d3-9aded9be2879", "AQAAAAEAACcQAAAAENf7tO0j4KuEykJ++J0xKjFT9ub+YayXoWYEfdmeC8Ku5GnVvh9Rd2XLyIw3j/2tSw==", "945c6330-c200-4dde-bb5e-4f6e1a5f332d" });

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Users",
                keyColumn: "Id",
                keyValue: "F9225B41-479A-4FF5-B06D-8FAD2C322094",
                columns: new[] { "ConcurrencyStamp", "LastName", "NormalizedEmail", "PasswordHash", "SecurityStamp" },
                values: new object[] { "ffde445e-97d8-4fdd-96e9-e5bcf0e411cf", "Operador", "OPERADOR@GMAIL.COM", "AQAAAAEAACcQAAAAEJoZM3PP+WS310fLSblI7u7p83mgO33TLoUufisOg2fTLtyvDSGj0Sx0iyVH81jMZQ==", "1c495e0b-8254-4227-904d-1f489e174343" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PasswordRecovery",
                schema: "SIS");

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Roles",
                keyColumn: "Id",
                keyValue: "2AFAAFDE-163C-4380-9705-507EEE6E66CA",
                column: "ConcurrencyStamp",
                value: "8b6cc20e-ae28-402d-81c4-6b8f6f9e2c67");

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Roles",
                keyColumn: "Id",
                keyValue: "A5BEDA3F-DA46-4909-8425-99D569F1171B",
                column: "ConcurrencyStamp",
                value: "d44c450d-4ba2-4847-ac9c-406171301c82");

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Users",
                keyColumn: "Id",
                keyValue: "8113E511-2B51-43A6-AE54-87FEE00C9546",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "749da2d6-aa1c-4520-b5e8-b1e9a10a5ac6", "AQAAAAEAACcQAAAAEL9OneVuM6r2D0KaEFd9EvZVsu1olcticxgKkS9z13/sjKOp1T7phEtCGAoo0UOmKg==", "3c06af82-57e1-4d3d-9cbb-45514af46f32" });

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Users",
                keyColumn: "Id",
                keyValue: "F9225B41-479A-4FF5-B06D-8FAD2C322094",
                columns: new[] { "ConcurrencyStamp", "LastName", "NormalizedEmail", "PasswordHash", "SecurityStamp" },
                values: new object[] { "43677a5c-8a10-494d-b498-1269e7e35ebe", "Admin", "ADMIN@GMAIL.COM", "AQAAAAEAACcQAAAAEDTKtbhMUUFfPa3fPPgZVMs1kwZybctxlKTzEfN1RtQo61tfD8JUvCgYwGXAu0fgfQ==", "29a52b20-aba1-42f1-b9cc-ee6b36489f07" });
        }
    }
}
