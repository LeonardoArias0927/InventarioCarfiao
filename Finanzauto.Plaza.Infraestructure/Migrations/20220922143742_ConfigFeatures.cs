using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Infrastructure.Migrations
{
    public partial class ConfigFeatures : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Features_TypeFeatures_TypeFeatureId",
                schema: "P",
                table: "Features");

            migrationBuilder.DropTable(
                name: "TypeFeatures",
                schema: "P");

            migrationBuilder.DropTable(
                name: "VehicleFeatures",
                schema: "P");

            migrationBuilder.DropIndex(
                name: "IX_Features_TypeFeatureId",
                schema: "P",
                table: "Features");

            migrationBuilder.DropColumn(
                name: "TypeFeatureId",
                schema: "P",
                table: "Features");

            migrationBuilder.RenameColumn(
                name: "Description",
                schema: "P",
                table: "Features",
                newName: "Name");

            migrationBuilder.AddColumn<decimal>(
                name: "Value",
                schema: "P",
                table: "Features",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "VehicleFeatureExceptions",
                schema: "P",
                columns: table => new
                {
                    FeatureId = table.Column<int>(type: "int", nullable: false),
                    VehicleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Value = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleFeatureExceptions", x => new { x.VehicleId, x.FeatureId });
                    table.ForeignKey(
                        name: "FK_VehicleFeatureExceptions_Features_FeatureId",
                        column: x => x.FeatureId,
                        principalSchema: "P",
                        principalTable: "Features",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VehicleFeatureExceptions_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalSchema: "P",
                        principalTable: "Vehicles",
                        principalColumn: "VehicleId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VehicleFeatureExceptions_FeatureId",
                schema: "P",
                table: "VehicleFeatureExceptions",
                column: "FeatureId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VehicleFeatureExceptions",
                schema: "P");

            migrationBuilder.DropColumn(
                name: "Value",
                schema: "P",
                table: "Features");

            migrationBuilder.RenameColumn(
                name: "Name",
                schema: "P",
                table: "Features",
                newName: "Description");

            migrationBuilder.AddColumn<int>(
                name: "TypeFeatureId",
                schema: "P",
                table: "Features",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "TypeFeatures",
                schema: "P",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TypeFeatures", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VehicleFeatures",
                schema: "P",
                columns: table => new
                {
                    VehicleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FeatureId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleFeatures", x => new { x.VehicleId, x.FeatureId });
                    table.ForeignKey(
                        name: "FK_VehicleFeatures_Features_FeatureId",
                        column: x => x.FeatureId,
                        principalSchema: "P",
                        principalTable: "Features",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VehicleFeatures_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalSchema: "P",
                        principalTable: "Vehicles",
                        principalColumn: "VehicleId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Features_TypeFeatureId",
                schema: "P",
                table: "Features",
                column: "TypeFeatureId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleFeatures_FeatureId",
                schema: "P",
                table: "VehicleFeatures",
                column: "FeatureId");

            migrationBuilder.AddForeignKey(
                name: "FK_Features_TypeFeatures_TypeFeatureId",
                schema: "P",
                table: "Features",
                column: "TypeFeatureId",
                principalSchema: "P",
                principalTable: "TypeFeatures",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
