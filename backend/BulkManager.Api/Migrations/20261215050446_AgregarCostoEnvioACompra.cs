using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BulkManager.Api.Migrations
{
    /// <inheritdoc />
    public partial class AgregarCostoEnvioACompra : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "CostoEnvio",
                table: "Compras",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddCheckConstraint(
                name: "ck_compra_costo_envio",
                table: "Compras",
                sql: "\"CostoEnvio\" >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_compra_costo_envio",
                table: "Compras");

            migrationBuilder.DropColumn(
                name: "CostoEnvio",
                table: "Compras");
        }
    }
}
