using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SupplierApi.Migrations
{
    /// <inheritdoc />
    public partial class AddSupplierNotifications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SupplierNotifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SupplierId = table.Column<int>(type: "int", nullable: false),
                    SupplyRequestId = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierNotifications", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SupplierNotifications_SupplierId_SupplyRequestId",
                table: "SupplierNotifications",
                columns: new[] { "SupplierId", "SupplyRequestId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SupplierNotifications");
        }
    }
}
