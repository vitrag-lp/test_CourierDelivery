using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VehicleService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class secondtwo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Vehicles",
                columns: new[] { "Id", "AssignedAt", "CreatedAt", "CurrentPackageId", "ExpectedFreeAt", "IsDeleted", "MaxCarriableWeight", "MaxSpeed", "Name", "Notes", "RegistrationNumber", "Status", "Type", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000002"), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, false, 50m, 60m, "Rapid MotorBike 1", "High-speed motor bike for lightweight urgent parcels.", "MH12AB5678", "Available", "MotorBike", null },
                    { new Guid("00000000-0000-0000-0000-000000000003"), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, false, 200m, 70m, "City Van 1", "Medium-capacity van for city and suburban deliveries.", "MH12CD1111", "Available", "Van", null },
                    { new Guid("00000000-0000-0000-0000-000000000004"), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, false, 200m, 70m, "City Van 2", "Second medium-capacity van — twin to Van 1.", "MH12CD2222", "Available", "Van", null },
                    { new Guid("00000000-0000-0000-0000-000000000005"), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, false, 1500m, 50m, "Heavy Truck 1", "Large truck for bulk and heavy freight.", "MH12EF3333", "Available", "Truck", null },
                    { new Guid("00000000-0000-0000-0000-000000000006"), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, false, 150m, 80m, "Eco Electric 1", "Zero-emission electric car for mid-weight deliveries.", "MH12GH4444", "Available", "ElectricCar", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000006"));
        }
    }
}
