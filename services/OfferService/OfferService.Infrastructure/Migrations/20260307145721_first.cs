using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OfferService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class first : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Offers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    DiscountPercent = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    MinWeight = table.Column<decimal>(type: "decimal(10,3)", nullable: false),
                    MaxWeight = table.Column<decimal>(type: "decimal(10,3)", nullable: false),
                    MinDistance = table.Column<decimal>(type: "decimal(10,3)", nullable: false),
                    MaxDistance = table.Column<decimal>(type: "decimal(10,3)", nullable: false),
                    ValidFrom = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ValidTo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Offers", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Offers",
                columns: new[] { "Id", "Code", "CreatedAt", "Description", "DiscountPercent", "IsActive", "IsDeleted", "MaxDistance", "MaxWeight", "MinDistance", "MinWeight", "Name", "UpdatedAt", "ValidFrom", "ValidTo" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000001"), "OFR001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "10% discount for heavy packages on long-haul routes (200–500 km, 70–200 kg).", 10m, true, false, 500m, 200m, 200m, 70m, "Heavy Long-Haul Discount", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("00000000-0000-0000-0000-000000000002"), "OFR002", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "7% discount for bulk packages on short routes (50–150 km, 100–250 kg).", 7m, true, false, 150m, 250m, 50m, 100m, "Bulk Short-Haul Discount", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("00000000-0000-0000-0000-000000000003"), "OFR003", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "5% discount for light packages on medium routes (50–250 km, 10–150 kg).", 5m, true, false, 250m, 150m, 50m, 10m, "Light Package Discount", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Offers_Code",
                table: "Offers",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Offers_IsActive",
                table: "Offers",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_ValidFrom",
                table: "Offers",
                column: "ValidFrom");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Offers");
        }
    }
}
