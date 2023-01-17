using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Infrastructure.Migrations
{
    public partial class AddInsurancesVehicle : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "AccidentInsurance",
                schema: "P",
                table: "Vehicles",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "InsuraceFinancialProtection",
                schema: "P",
                table: "Vehicles",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "LifeInsurance",
                schema: "P",
                table: "Vehicles",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "UnlimitedWashes",
                schema: "P",
                table: "Vehicles",
                type: "decimal(18,2)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccidentInsurance",
                schema: "P",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "InsuraceFinancialProtection",
                schema: "P",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "LifeInsurance",
                schema: "P",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "UnlimitedWashes",
                schema: "P",
                table: "Vehicles");
        }
    }
}
