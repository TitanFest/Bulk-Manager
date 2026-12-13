using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace BulkManager.Api.Migrations
{
    /// <inheritdoc />
    public partial class CrearMovimientosInventario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddUniqueConstraint(
                name: "AK_DetallesCompra_NegocioId_Id",
                table: "DetallesCompra",
                columns: new[] { "NegocioId", "Id" });

            migrationBuilder.CreateTable(
                name: "Movimientos",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NegocioId = table.Column<int>(type: "integer", nullable: false),
                    VarianteProductoId = table.Column<int>(type: "integer", nullable: false),
                    DetalleCompraId = table.Column<int>(type: "integer", nullable: true),
                    Tipo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Cantidad = table.Column<int>(type: "integer", nullable: false),
                    CostoUnitario = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    ProveedorId = table.Column<int>(type: "integer", nullable: true),
                    Motivo = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    CreadoPorUsuarioId = table.Column<string>(type: "text", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movimientos", x => x.Id);
                    table.CheckConstraint("ck_movimiento_cantidad", "\"Cantidad\" <> 0");
                    table.CheckConstraint("ck_movimiento_costo", "\"CostoUnitario\" IS NULL OR \"CostoUnitario\" >= 0");
                    table.ForeignKey(
                        name: "FK_Movimientos_AspNetUsers_CreadoPorUsuarioId",
                        column: x => x.CreadoPorUsuarioId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Movimientos_DetallesCompra_NegocioId_DetalleCompraId",
                        columns: x => new { x.NegocioId, x.DetalleCompraId },
                        principalTable: "DetallesCompra",
                        principalColumns: new[] { "NegocioId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Movimientos_Proveedores_NegocioId_ProveedorId",
                        columns: x => new { x.NegocioId, x.ProveedorId },
                        principalTable: "Proveedores",
                        principalColumns: new[] { "NegocioId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Movimientos_Variantes_NegocioId_VarianteProductoId",
                        columns: x => new { x.NegocioId, x.VarianteProductoId },
                        principalTable: "Variantes",
                        principalColumns: new[] { "NegocioId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Movimientos_CreadoPorUsuarioId",
                table: "Movimientos",
                column: "CreadoPorUsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Movimientos_DetalleCompraId",
                table: "Movimientos",
                column: "DetalleCompraId");

            migrationBuilder.CreateIndex(
                name: "IX_Movimientos_NegocioId_DetalleCompraId",
                table: "Movimientos",
                columns: new[] { "NegocioId", "DetalleCompraId" });

            migrationBuilder.CreateIndex(
                name: "IX_Movimientos_NegocioId_ProveedorId",
                table: "Movimientos",
                columns: new[] { "NegocioId", "ProveedorId" });

            migrationBuilder.CreateIndex(
                name: "IX_Movimientos_NegocioId_VarianteProductoId",
                table: "Movimientos",
                columns: new[] { "NegocioId", "VarianteProductoId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Movimientos");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_DetallesCompra_NegocioId_Id",
                table: "DetallesCompra");
        }
    }
}
