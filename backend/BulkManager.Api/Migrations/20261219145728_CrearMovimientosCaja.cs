using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace BulkManager.Api.Migrations
{
    /// <inheritdoc />
    public partial class CrearMovimientosCaja : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "FechaAperturaCaja",
                table: "Negocios",
                type: "date",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MovimientosCaja",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NegocioId = table.Column<int>(type: "integer", nullable: false),
                    CuentaId = table.Column<int>(type: "integer", nullable: false),
                    Fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    Tipo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Monto = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    PagoVentaId = table.Column<int>(type: "integer", nullable: true),
                    TransferenciaId = table.Column<Guid>(type: "uuid", nullable: true),
                    AnulaMovimientoId = table.Column<long>(type: "bigint", nullable: true),
                    Motivo = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    CreadoPorUsuarioId = table.Column<string>(type: "text", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovimientosCaja", x => x.Id);
                    table.UniqueConstraint("AK_MovimientosCaja_NegocioId_Id", x => new { x.NegocioId, x.Id });
                    table.CheckConstraint("ck_movcaja_ajuste_motivo", "\"Tipo\" <> 'Ajuste' OR (\"Motivo\" IS NOT NULL AND \"Motivo\" <> '')");
                    table.CheckConstraint("ck_movcaja_anulacion", "(\"Tipo\" = 'Anulacion') = (\"AnulaMovimientoId\" IS NOT NULL)");
                    table.CheckConstraint("ck_movcaja_monto", "\"Monto\" <> 0");
                    table.CheckConstraint("ck_movcaja_pago", "(\"Tipo\" = 'CobroVenta') = (\"PagoVentaId\" IS NOT NULL)");
                    table.CheckConstraint("ck_movcaja_signo", "(\"Tipo\" IN ('SaldoInicial', 'CobroVenta', 'Aporte', 'TransferenciaEntrada') AND \"Monto\" > 0) OR (\"Tipo\" IN ('Retiro', 'TransferenciaSalida') AND \"Monto\" < 0) OR \"Tipo\" IN ('Ajuste', 'Anulacion')");
                    table.CheckConstraint("ck_movcaja_transferencia", "(\"Tipo\" IN ('TransferenciaEntrada', 'TransferenciaSalida')) = (\"TransferenciaId\" IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_MovimientosCaja_AspNetUsers_CreadoPorUsuarioId",
                        column: x => x.CreadoPorUsuarioId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MovimientosCaja_Cuentas_NegocioId_CuentaId",
                        columns: x => new { x.NegocioId, x.CuentaId },
                        principalTable: "Cuentas",
                        principalColumns: new[] { "NegocioId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MovimientosCaja_MovimientosCaja_NegocioId_AnulaMovimientoId",
                        columns: x => new { x.NegocioId, x.AnulaMovimientoId },
                        principalTable: "MovimientosCaja",
                        principalColumns: new[] { "NegocioId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MovimientosCaja_PagosVenta_NegocioId_PagoVentaId",
                        columns: x => new { x.NegocioId, x.PagoVentaId },
                        principalTable: "PagosVenta",
                        principalColumns: new[] { "NegocioId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "Negocios",
                keyColumn: "Id",
                keyValue: 1,
                column: "FechaAperturaCaja",
                value: null);

            migrationBuilder.UpdateData(
                table: "Negocios",
                keyColumn: "Id",
                keyValue: 2,
                column: "FechaAperturaCaja",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosCaja_AnulaMovimientoId",
                table: "MovimientosCaja",
                column: "AnulaMovimientoId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosCaja_CreadoPorUsuarioId",
                table: "MovimientosCaja",
                column: "CreadoPorUsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosCaja_CuentaId",
                table: "MovimientosCaja",
                column: "CuentaId",
                unique: true,
                filter: "\"Tipo\" = 'SaldoInicial'");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosCaja_NegocioId_AnulaMovimientoId",
                table: "MovimientosCaja",
                columns: new[] { "NegocioId", "AnulaMovimientoId" });

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosCaja_NegocioId_CuentaId",
                table: "MovimientosCaja",
                columns: new[] { "NegocioId", "CuentaId" });

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosCaja_NegocioId_PagoVentaId",
                table: "MovimientosCaja",
                columns: new[] { "NegocioId", "PagoVentaId" });

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosCaja_PagoVentaId",
                table: "MovimientosCaja",
                column: "PagoVentaId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosCaja_TransferenciaId",
                table: "MovimientosCaja",
                column: "TransferenciaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MovimientosCaja");

            migrationBuilder.DropColumn(
                name: "FechaAperturaCaja",
                table: "Negocios");
        }
    }
}
