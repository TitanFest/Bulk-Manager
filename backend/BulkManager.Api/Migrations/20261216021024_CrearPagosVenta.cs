using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace BulkManager.Api.Migrations
{
    /// <inheritdoc />
    public partial class CrearPagosVenta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PagosVenta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NegocioId = table.Column<int>(type: "integer", nullable: false),
                    VentaId = table.Column<int>(type: "integer", nullable: false),
                    Fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    Monto = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Metodo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Notas = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    Anulado = table.Column<bool>(type: "boolean", nullable: false),
                    CreadoPorUsuarioId = table.Column<string>(type: "text", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PagosVenta", x => x.Id);
                    table.UniqueConstraint("AK_PagosVenta_NegocioId_Id", x => new { x.NegocioId, x.Id });
                    table.CheckConstraint("ck_pago_venta_monto", "\"Monto\" > 0");
                    table.ForeignKey(
                        name: "FK_PagosVenta_AspNetUsers_CreadoPorUsuarioId",
                        column: x => x.CreadoPorUsuarioId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PagosVenta_Ventas_NegocioId_VentaId",
                        columns: x => new { x.NegocioId, x.VentaId },
                        principalTable: "Ventas",
                        principalColumns: new[] { "NegocioId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PagosVenta_CreadoPorUsuarioId",
                table: "PagosVenta",
                column: "CreadoPorUsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_PagosVenta_NegocioId_VentaId",
                table: "PagosVenta",
                columns: new[] { "NegocioId", "VentaId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PagosVenta");
        }
    }
}
