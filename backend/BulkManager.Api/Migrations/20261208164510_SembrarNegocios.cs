using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BulkManager.Api.Migrations
{
    /// <inheritdoc />
    public partial class SembrarNegocios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Negocios",
                columns: new[] { "Id", "Activo", "CreadoEn", "Nombre" },
                values: new object[,]
                {
                    { 1, true, new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Utc), "Bulk" },
                    { 2, true, new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Utc), "Bulk Women" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Negocios",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Negocios",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
