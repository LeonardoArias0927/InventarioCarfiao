using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Identity.Migrations
{
    public partial class Initials : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                schema: "SIS",
                table: "AspNetRoleClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                schema: "SIS",
                table: "AspNetUserClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                schema: "SIS",
                table: "AspNetUserLogins");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                schema: "SIS",
                table: "AspNetUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                schema: "SIS",
                table: "AspNetUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                schema: "SIS",
                table: "AspNetUserTokens");

            migrationBuilder.DropForeignKey(
                name: "FK_RefreshTokens_AspNetUsers_UserId",
                schema: "SIS",
                table: "RefreshTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserTokens",
                schema: "SIS",
                table: "AspNetUserTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUsers",
                schema: "SIS",
                table: "AspNetUsers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserRoles",
                schema: "SIS",
                table: "AspNetUserRoles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserLogins",
                schema: "SIS",
                table: "AspNetUserLogins");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserClaims",
                schema: "SIS",
                table: "AspNetUserClaims");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetRoles",
                schema: "SIS",
                table: "AspNetRoles");

            migrationBuilder.RenameTable(
                name: "AspNetUserTokens",
                schema: "SIS",
                newName: "UserTokens",
                newSchema: "SIS");

            migrationBuilder.RenameTable(
                name: "AspNetUsers",
                schema: "SIS",
                newName: "Users",
                newSchema: "SIS");

            migrationBuilder.RenameTable(
                name: "AspNetUserRoles",
                schema: "SIS",
                newName: "UserRoles",
                newSchema: "SIS");

            migrationBuilder.RenameTable(
                name: "AspNetUserLogins",
                schema: "SIS",
                newName: "UserLogins",
                newSchema: "SIS");

            migrationBuilder.RenameTable(
                name: "AspNetUserClaims",
                schema: "SIS",
                newName: "UserClaims",
                newSchema: "SIS");

            migrationBuilder.RenameTable(
                name: "AspNetRoles",
                schema: "SIS",
                newName: "Roles",
                newSchema: "SIS");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserRoles_RoleId",
                schema: "SIS",
                table: "UserRoles",
                newName: "IX_UserRoles_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserLogins_UserId",
                schema: "SIS",
                table: "UserLogins",
                newName: "IX_UserLogins_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserClaims_UserId",
                schema: "SIS",
                table: "UserClaims",
                newName: "IX_UserClaims_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserTokens",
                schema: "SIS",
                table: "UserTokens",
                columns: new[] { "UserId", "LoginProvider", "Name" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Users",
                schema: "SIS",
                table: "Users",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserRoles",
                schema: "SIS",
                table: "UserRoles",
                columns: new[] { "UserId", "RoleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserLogins",
                schema: "SIS",
                table: "UserLogins",
                columns: new[] { "LoginProvider", "ProviderKey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserClaims",
                schema: "SIS",
                table: "UserClaims",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Roles",
                schema: "SIS",
                table: "Roles",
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

            migrationBuilder.AddForeignKey(
                name: "FK_RefreshTokens_Users_UserId",
                schema: "SIS",
                table: "RefreshTokens",
                column: "UserId",
                principalSchema: "SIS",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserClaims_Users_UserId",
                schema: "SIS",
                table: "UserClaims",
                column: "UserId",
                principalSchema: "SIS",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserLogins_Users_UserId",
                schema: "SIS",
                table: "UserLogins",
                column: "UserId",
                principalSchema: "SIS",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserRoles_Roles_RoleId",
                schema: "SIS",
                table: "UserRoles",
                column: "RoleId",
                principalSchema: "SIS",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserRoles_Users_UserId",
                schema: "SIS",
                table: "UserRoles",
                column: "UserId",
                principalSchema: "SIS",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserTokens_Users_UserId",
                schema: "SIS",
                table: "UserTokens",
                column: "UserId",
                principalSchema: "SIS",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetRoleClaims_Roles_RoleId",
                schema: "SIS",
                table: "AspNetRoleClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_RefreshTokens_Users_UserId",
                schema: "SIS",
                table: "RefreshTokens");

            migrationBuilder.DropForeignKey(
                name: "FK_UserClaims_Users_UserId",
                schema: "SIS",
                table: "UserClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_UserLogins_Users_UserId",
                schema: "SIS",
                table: "UserLogins");

            migrationBuilder.DropForeignKey(
                name: "FK_UserRoles_Roles_RoleId",
                schema: "SIS",
                table: "UserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_UserRoles_Users_UserId",
                schema: "SIS",
                table: "UserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_UserTokens_Users_UserId",
                schema: "SIS",
                table: "UserTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserTokens",
                schema: "SIS",
                table: "UserTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Users",
                schema: "SIS",
                table: "Users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserRoles",
                schema: "SIS",
                table: "UserRoles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserLogins",
                schema: "SIS",
                table: "UserLogins");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserClaims",
                schema: "SIS",
                table: "UserClaims");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Roles",
                schema: "SIS",
                table: "Roles");

            migrationBuilder.RenameTable(
                name: "UserTokens",
                schema: "SIS",
                newName: "AspNetUserTokens",
                newSchema: "SIS");

            migrationBuilder.RenameTable(
                name: "Users",
                schema: "SIS",
                newName: "AspNetUsers",
                newSchema: "SIS");

            migrationBuilder.RenameTable(
                name: "UserRoles",
                schema: "SIS",
                newName: "AspNetUserRoles",
                newSchema: "SIS");

            migrationBuilder.RenameTable(
                name: "UserLogins",
                schema: "SIS",
                newName: "AspNetUserLogins",
                newSchema: "SIS");

            migrationBuilder.RenameTable(
                name: "UserClaims",
                schema: "SIS",
                newName: "AspNetUserClaims",
                newSchema: "SIS");

            migrationBuilder.RenameTable(
                name: "Roles",
                schema: "SIS",
                newName: "AspNetRoles",
                newSchema: "SIS");

            migrationBuilder.RenameIndex(
                name: "IX_UserRoles_RoleId",
                schema: "SIS",
                table: "AspNetUserRoles",
                newName: "IX_AspNetUserRoles_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_UserLogins_UserId",
                schema: "SIS",
                table: "AspNetUserLogins",
                newName: "IX_AspNetUserLogins_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_UserClaims_UserId",
                schema: "SIS",
                table: "AspNetUserClaims",
                newName: "IX_AspNetUserClaims_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserTokens",
                schema: "SIS",
                table: "AspNetUserTokens",
                columns: new[] { "UserId", "LoginProvider", "Name" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUsers",
                schema: "SIS",
                table: "AspNetUsers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserRoles",
                schema: "SIS",
                table: "AspNetUserRoles",
                columns: new[] { "UserId", "RoleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserLogins",
                schema: "SIS",
                table: "AspNetUserLogins",
                columns: new[] { "LoginProvider", "ProviderKey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserClaims",
                schema: "SIS",
                table: "AspNetUserClaims",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetRoles",
                schema: "SIS",
                table: "AspNetRoles",
                column: "Id");

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2AFAAFDE-163C-4380-9705-507EEE6E66CA",
                column: "ConcurrencyStamp",
                value: "86d3e18e-2883-46ca-9b76-81e6c4cd3c44");

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "A5BEDA3F-DA46-4909-8425-99D569F1171B",
                column: "ConcurrencyStamp",
                value: "096467e4-574a-450b-8d8a-1e13e4008a49");

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8113E511-2B51-43A6-AE54-87FEE00C9546",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "06f9588c-d315-4a3a-9a41-c73efd0fe95e", "AQAAAAEAACcQAAAAELqVHaeueQCrkYM4U8WXyR29/g1lv7ZcmZf5rlKOn6CDBhXoEIqsmuWeowlPoKFX4A==", "f639e0a0-b6a5-4271-bf7c-3dabefbeb962" });

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "F9225B41-479A-4FF5-B06D-8FAD2C322094",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "d93facf5-c2dc-4735-a189-7e1d8f4e41bc", "AQAAAAEAACcQAAAAEEfTzl4icWoNn0XytWnWCSrqvsDpOkrm5yXlgQ96uXzoMgjXTqUtLIWvvWI+banq4A==", "4530427d-c425-44ff-9772-2a2ef3e7ec8d" });

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                schema: "SIS",
                table: "AspNetRoleClaims",
                column: "RoleId",
                principalSchema: "SIS",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                schema: "SIS",
                table: "AspNetUserClaims",
                column: "UserId",
                principalSchema: "SIS",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                schema: "SIS",
                table: "AspNetUserLogins",
                column: "UserId",
                principalSchema: "SIS",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                schema: "SIS",
                table: "AspNetUserRoles",
                column: "RoleId",
                principalSchema: "SIS",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                schema: "SIS",
                table: "AspNetUserRoles",
                column: "UserId",
                principalSchema: "SIS",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                schema: "SIS",
                table: "AspNetUserTokens",
                column: "UserId",
                principalSchema: "SIS",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RefreshTokens_AspNetUsers_UserId",
                schema: "SIS",
                table: "RefreshTokens",
                column: "UserId",
                principalSchema: "SIS",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
