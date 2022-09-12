using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Identity.Migrations
{
    public partial class AddTRecoveryPassword : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PasswordRecovery",
                schema: "SIS");

            migrationBuilder.CreateTable(
                name: "PasswordRecoveries",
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
                    table.PrimaryKey("PK_PasswordRecoveries", x => x.RecoveryId);
                });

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

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PasswordRecoveries",
                schema: "SIS");

            migrationBuilder.CreateTable(
                name: "PasswordRecovery",
                schema: "SIS",
                columns: table => new
                {
                    RecoveryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OldPassword = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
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
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "ffde445e-97d8-4fdd-96e9-e5bcf0e411cf", "AQAAAAEAACcQAAAAEJoZM3PP+WS310fLSblI7u7p83mgO33TLoUufisOg2fTLtyvDSGj0Sx0iyVH81jMZQ==", "1c495e0b-8254-4227-904d-1f489e174343" });
        }
    }
}
