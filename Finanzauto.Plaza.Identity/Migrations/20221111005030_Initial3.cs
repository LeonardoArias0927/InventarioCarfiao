using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Identity.Migrations
{
    public partial class Initial3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Roles",
                keyColumn: "Id",
                keyValue: "2AFAAFDE-163C-4380-9705-507EEE6E66CA",
                column: "ConcurrencyStamp",
                value: "d9e337f8-668d-4c1d-9765-93dc05587de9");

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Roles",
                keyColumn: "Id",
                keyValue: "A5BEDA3F-DA46-4909-8425-99D569F1171B",
                column: "ConcurrencyStamp",
                value: "b4d91c17-8666-468f-a622-7411b0fcfccb");

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Users",
                keyColumn: "Id",
                keyValue: "8113E511-2B51-43A6-AE54-87FEE00C9546",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "6403624f-1230-4f1a-8bc2-f10bc1e23475", "AQAAAAEAACcQAAAAEJtfxYqyn0TCHZPXFFE8HjqDXb4g/q/PVGPb6WE3zttXR1GapuJn0qN0dQ5YeE34Dg==", "0641d0bc-321a-4cc2-b871-ec4369a79c4b" });

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Users",
                keyColumn: "Id",
                keyValue: "F9225B41-479A-4FF5-B06D-8FAD2C322094",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "a381dbd4-39e2-48dc-8aac-795f526fda71", "AQAAAAEAACcQAAAAECCf01AZB/t+nnJD5OpAMAtQKKNpPvZyVnEBqsb8eYAuK0fDovIk8ciBwomsqeMcIQ==", "faa9f3e8-5b04-4202-9200-b3dbb8a0a08b" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Roles",
                keyColumn: "Id",
                keyValue: "2AFAAFDE-163C-4380-9705-507EEE6E66CA",
                column: "ConcurrencyStamp",
                value: "bbf9a738-fa92-4254-9188-f414afae2db2");

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Roles",
                keyColumn: "Id",
                keyValue: "A5BEDA3F-DA46-4909-8425-99D569F1171B",
                column: "ConcurrencyStamp",
                value: "c87d0554-458c-42b5-9627-e96a9ac6413e");

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Users",
                keyColumn: "Id",
                keyValue: "8113E511-2B51-43A6-AE54-87FEE00C9546",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "d6be7c0a-987b-4050-83e3-2980df4cfa45", "AQAAAAEAACcQAAAAELtizc+F1E2xX8NqhjlF6zTDTG5X9LrawakHa7NOa6d6qf3UwX/JE4iyHx2tOgJo6Q==", "38d73c8b-09a9-4f56-b6e3-17e2e6ef4a51" });

            migrationBuilder.UpdateData(
                schema: "SIS",
                table: "Users",
                keyColumn: "Id",
                keyValue: "F9225B41-479A-4FF5-B06D-8FAD2C322094",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "b593c31e-d993-42cc-bd66-7886c4c68d5b", "AQAAAAEAACcQAAAAEN2vq/GQnQ2km+h4XoDL4snRlQdrr2VwZ2j5b3E5mj8pE1eWsw0UeEr01UcKkkbAnA==", "3cc99079-892b-4174-a591-b63ec5d1f8c9" });
        }
    }
}
