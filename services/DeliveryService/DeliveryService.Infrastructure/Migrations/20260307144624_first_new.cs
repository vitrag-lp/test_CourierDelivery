using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeliveryService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class first_new : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DeliveryRecords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PackageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Weight = table.Column<decimal>(type: "decimal(10,3)", nullable: false),
                    Distance = table.Column<decimal>(type: "decimal(10,3)", nullable: false),
                    BaseDeliveryCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    WeightCharge = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DistanceCharge = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    AssignedVehicleId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AssignedVehicleName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    VehicleMaxSpeed = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    EstimatedHours = table.Column<double>(type: "float", nullable: true),
                    EstimatedDelivery = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsScheduled = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    ScheduleMessage = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeliveryRecords", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DeliveryRecords_CreatedAt",
                table: "DeliveryRecords",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_DeliveryRecords_PackageId",
                table: "DeliveryRecords",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_DeliveryRecords_Status",
                table: "DeliveryRecords",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DeliveryRecords");
        }
    }
}
