using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finanzauto.Plaza.Infrastructure.Migrations
{
    public partial class addRequestTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TypeObservations",
                schema: "P",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TypeObservations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TypeRequests",
                schema: "P",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TypeRequests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TypeVisits",
                schema: "P",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TypeVisits", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Observations",
                schema: "P",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Value = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TypeObservationId = table.Column<int>(type: "int", nullable: false),
                    StatusVehicleId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Observations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Observations_StatusVehicles_StatusVehicleId",
                        column: x => x.StatusVehicleId,
                        principalSchema: "P",
                        principalTable: "StatusVehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Observations_TypeObservations_TypeObservationId",
                        column: x => x.TypeObservationId,
                        principalSchema: "P",
                        principalTable: "TypeObservations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UsersTypeRequest",
                schema: "P",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TypeRequestId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsersTypeRequest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UsersTypeRequest_TypeRequests_TypeRequestId",
                        column: x => x.TypeRequestId,
                        principalSchema: "P",
                        principalTable: "TypeRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Request",
                schema: "P",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VehicleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DateRequest = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StatusVehicleId = table.Column<int>(type: "int", nullable: false),
                    ScheduledDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TypeRequestId = table.Column<int>(type: "int", nullable: false),
                    ProviderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TypeVisitId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Request", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Request_StatusVehicles_StatusVehicleId",
                        column: x => x.StatusVehicleId,
                        principalSchema: "P",
                        principalTable: "StatusVehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Request_TypeRequests_TypeRequestId",
                        column: x => x.TypeRequestId,
                        principalSchema: "P",
                        principalTable: "TypeRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Request_TypeVisits_TypeVisitId",
                        column: x => x.TypeVisitId,
                        principalSchema: "P",
                        principalTable: "TypeVisits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Request_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalSchema: "P",
                        principalTable: "Vehicles",
                        principalColumn: "VehicleId",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "DetailRequests",
                schema: "P",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestId = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Value = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Acepted = table.Column<bool>(type: "bit", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetailRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DetailRequests_Request_RequestId",
                        column: x => x.RequestId,
                        principalSchema: "P",
                        principalTable: "Request",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DetailRequests_RequestId",
                schema: "P",
                table: "DetailRequests",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_Observations_StatusVehicleId",
                schema: "P",
                table: "Observations",
                column: "StatusVehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_Observations_TypeObservationId",
                schema: "P",
                table: "Observations",
                column: "TypeObservationId");

            migrationBuilder.CreateIndex(
                name: "IX_Request_StatusVehicleId",
                schema: "P",
                table: "Request",
                column: "StatusVehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_Request_TypeRequestId",
                schema: "P",
                table: "Request",
                column: "TypeRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_Request_TypeVisitId",
                schema: "P",
                table: "Request",
                column: "TypeVisitId");

            migrationBuilder.CreateIndex(
                name: "IX_Request_VehicleId",
                schema: "P",
                table: "Request",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_UsersTypeRequest_TypeRequestId",
                schema: "P",
                table: "UsersTypeRequest",
                column: "TypeRequestId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DetailRequests",
                schema: "P");

            migrationBuilder.DropTable(
                name: "Observations",
                schema: "P");

            migrationBuilder.DropTable(
                name: "UsersTypeRequest",
                schema: "P");

            migrationBuilder.DropTable(
                name: "Request",
                schema: "P");

            migrationBuilder.DropTable(
                name: "TypeObservations",
                schema: "P");

            migrationBuilder.DropTable(
                name: "TypeRequests",
                schema: "P");

            migrationBuilder.DropTable(
                name: "TypeVisits",
                schema: "P");
        }
    }
}
