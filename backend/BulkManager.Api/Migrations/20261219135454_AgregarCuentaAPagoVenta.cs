using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BulkManager.Api.Migrations
{
    /// <inheritdoc />
    public partial class AgregarCuentaAPagoVenta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CuentaId",
                table: "PagosVenta",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PagosVenta_NegocioId_CuentaId",
                table: "PagosVenta",
                columns: new[] { "NegocioId", "CuentaId" });

            migrationBuilder.AddCheckConstraint(
                name: "ck_pago_venta_otro_sin_cuenta",
                table: "PagosVenta",
                sql: "\"Metodo\" <> 'Otro' OR \"CuentaId\" IS NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_PagosVenta_Cuentas_NegocioId_CuentaId",
                table: "PagosVenta",
                columns: new[] { "NegocioId", "CuentaId" },
                principalTable: "Cuentas",
                principalColumns: new[] { "NegocioId", "Id" },
                onDelete: ReferentialAction.Restrict);

            // Los pagos en efectivo ya hechos pasan a la cuenta de efectivo de su negocio
            migrationBuilder.Sql("""
                UPDATE "PagosVenta" AS p
                SET "CuentaId" = c."Id"
                FROM "Cuentas" AS c
                WHERE c."NegocioId" = p."NegocioId"
                  AND c."Tipo" = 'Efectivo'
                  AND p."Metodo" = 'Efectivo';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PagosVenta_Cuentas_NegocioId_CuentaId",
                table: "PagosVenta");

            migrationBuilder.DropIndex(
                name: "IX_PagosVenta_NegocioId_CuentaId",
                table: "PagosVenta");

            migrationBuilder.DropCheckConstraint(
                name: "ck_pago_venta_otro_sin_cuenta",
                table: "PagosVenta");

            migrationBuilder.DropColumn(
                name: "CuentaId",
                table: "PagosVenta");
        }
    }
}
