using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Infrastructure.Migrations
{
    public partial class changeValueColserauto : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BoolValue",
                schema: "P",
                table: "ColserautoVehicles");

            migrationBuilder.DropColumn(
                name: "NumericValue",
                schema: "P",
                table: "ColserautoVehicles");

            migrationBuilder.RenameColumn(
                name: "StringValue",
                schema: "P",
                table: "ColserautoVehicles",
                newName: "value");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.RenameColumn(
            //    name: "value",
            //    schema: "P",
            //    table: "ColserautoVehicles",
            //    newName: "StringValue");

            //migrationBuilder.AddColumn<bool>(
            //    name: "BoolValue",
            //    schema: "P",
            //    table: "ColserautoVehicles",
            //    type: "bit",
            //    nullable: true);

            //migrationBuilder.AddColumn<decimal>(
            //    name: "NumericValue",
            //    schema: "P",
            //    table: "ColserautoVehicles",
            //    type: "decimal(18,2)",
            //    nullable: true);
        }
    }
}
