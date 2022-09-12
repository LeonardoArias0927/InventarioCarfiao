using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Identity.Migrations
{
    public partial class RenameRoleClaims : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetRoleClaims_Roles_RoleId",
                schema: "SIS",
                table: "AspNetRoleClaims");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetRoleClaims",
                schema: "SIS",
                table: "AspNetRoleClaims");

            migrationBuilder.RenameTable(
                name: "AspNetRoleClaims",
                schema: "SIS",
                newName: "RoleClaims",
                newSchema: "SIS");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                schema: "SIS",
                table: "RoleClaims",
                newName: "IX_RoleClaims_RoleId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RoleClaims",
                schema: "SIS",
                table: "RoleClaims",
                column: "Id");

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
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "43677a5c-8a10-494d-b498-1269e7e35ebe", "AQAAAAEAACcQAAAAEDTKtbhMUUFfPa3fPPgZVMs1kwZybctxlKTzEfN1RtQo61tfD8JUvCgYwGXAu0fgfQ==", "29a52b20-aba1-42f1-b9cc-ee6b36489f07" });

            migrationBuilder.AddForeignKey(
                name: "FK_RoleClaims_Roles_RoleId",
                schema: "SIS",
                table: "RoleClaims",
                column: "RoleId",
                principalSchema: "SIS",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RoleClaims_Roles_RoleId",
                schema: "SIS",
                table: "RoleClaims");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RoleClaims",
                schema: "SIS",
                table: "RoleClaims");

            migrationBuilder.RenameTable(
                name: "RoleClaims",
                schema: "SIS",
                newName: "AspNetRoleClaims",
                newSchema: "SIS");

            migrationBuilder.RenameIndex(
                name: "IX_RoleClaims_RoleId",
                schema: "SIS",
                table: "AspNetRoleClaims",
                newName: "IX_AspNetRoleClaims_RoleId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetRoleClaims",
                schema: "SIS",
                table: "AspNetRoleClaims",
                column: "Id");

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Roles",
                keyColumn: "Id",
                keyValue: "2AFAAFDE-163C-4380-9705-507EEE6E66CA",
                column: "ConcurrencyStamp",
                value: "2eef87f3-e252-4a7e-aa12-c53cc5cb8efb");

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Roles",
                keyColumn: "Id",
                keyValue: "A5BEDA3F-DA46-4909-8425-99D569F1171B",
                column: "ConcurrencyStamp",
                value: "dca5e8ce-171a-48be-a1b0-5f772ac99501");

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Users",
                keyColumn: "Id",
                keyValue: "8113E511-2B51-43A6-AE54-87FEE00C9546",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "b51aa588-2307-4fc6-80f2-f1b43906719a", "AQAAAAEAACcQAAAAEOwL0zZFzgWRrca/8W5jnHNLn8L06nmqbTMt1gqACJAmIsLdZ9vuuN297PlSC42uIA==", "2b31b311-e721-46eb-a97f-660f61a0d7ab" });

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Users",
                keyColumn: "Id",
                keyValue: "F9225B41-479A-4FF5-B06D-8FAD2C322094",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "215ae88f-0b3e-44bc-8986-7ce90408649a", "AQAAAAEAACcQAAAAEA/0mkzlFhfV5iXWQI0akor9YFxir80dkeD3UCU2MFOVyXA59tYN2RK8spdBPP2lfA==", "ddfb37a1-2f03-4d33-b571-5db804ddbed2" });

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetRoleClaims_Roles_RoleId",
                schema: "SIS",
                table: "AspNetRoleClaims",
                column: "RoleId",
                principalSchema: "SIS",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
