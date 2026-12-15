using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace BulkManager.Api.Migrations
{
    /// <inheritdoc />
    public partial class CrearVentas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DetalleVentaId",
                table: "Movimientos",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "MovimientoOrigenId",
                table: "Movimientos",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Movimientos_NegocioId_Id",
                table: "Movimientos",
                columns: new[] { "NegocioId", "Id" });

            migrationBuilder.CreateTable(
                name: "Ventas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NegocioId = table.Column<int>(type: "integer", nullable: false),
                    ClienteId = table.Column<int>(type: "integer", nullable: true),
                    Fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    TipoDescuento = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ValorDescuento = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    MotivoDescuento = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    Notas = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CreadoPorUsuarioId = table.Column<string>(type: "text", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ventas", x => x.Id);
                    table.UniqueConstraint("AK_Ventas_NegocioId_Id", x => new { x.NegocioId, x.Id });
                    table.CheckConstraint("ck_venta_descuento", "\"ValorDescuento\" >= 0");
                    table.CheckConstraint("ck_venta_descuento_porcentaje", "\"TipoDescuento\" <> 'Porcentaje' OR \"ValorDescuento\" <= 100");
                    table.ForeignKey(
                        name: "FK_Ventas_AspNetUsers_CreadoPorUsuarioId",
                        column: x => x.CreadoPorUsuarioId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Ventas_Clientes_NegocioId_ClienteId",
                        columns: x => new { x.NegocioId, x.ClienteId },
                        principalTable: "Clientes",
                        principalColumns: new[] { "NegocioId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DetallesVenta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NegocioId = table.Column<int>(type: "integer", nullable: false),
                    VentaId = table.Column<int>(type: "integer", nullable: false),
                    VarianteProductoId = table.Column<int>(type: "integer", nullable: false),
                    Cantidad = table.Column<int>(type: "integer", nullable: false),
                    PrecioLista = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    TipoDescuento = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ValorDescuento = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    MotivoDescuento = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    PrecioFinalUnitario = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    DescuentoVentaAsignado = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetallesVenta", x => x.Id);
                    table.UniqueConstraint("AK_DetallesVenta_NegocioId_Id", x => new { x.NegocioId, x.Id });
                    table.CheckConstraint("ck_detalle_venta_cantidad", "\"Cantidad\" > 0");
                    table.CheckConstraint("ck_detalle_venta_descuento", "\"ValorDescuento\" >= 0");
                    table.CheckConstraint("ck_detalle_venta_descuento_asignado", "\"DescuentoVentaAsignado\" >= 0");
                    table.CheckConstraint("ck_detalle_venta_descuento_porcentaje", "\"TipoDescuento\" <> 'Porcentaje' OR \"ValorDescuento\" <= 100");
                    table.CheckConstraint("ck_detalle_venta_precio_final", "\"PrecioFinalUnitario\" >= 0");
                    table.CheckConstraint("ck_detalle_venta_precio_lista", "\"PrecioLista\" >= 0");
                    table.ForeignKey(
                        name: "FK_DetallesVenta_Variantes_NegocioId_VarianteProductoId",
                        columns: x => new { x.NegocioId, x.VarianteProductoId },
                        principalTable: "Variantes",
                        principalColumns: new[] { "NegocioId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DetallesVenta_Ventas_NegocioId_VentaId",
                        columns: x => new { x.NegocioId, x.VentaId },
                        principalTable: "Ventas",
                        principalColumns: new[] { "NegocioId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Movimientos_DetalleVentaId",
                table: "Movimientos",
                column: "DetalleVentaId");

            migrationBuilder.CreateIndex(
                name: "IX_Movimientos_MovimientoOrigenId",
                table: "Movimientos",
                column: "MovimientoOrigenId");

            migrationBuilder.CreateIndex(
                name: "IX_Movimientos_NegocioId_DetalleVentaId",
                table: "Movimientos",
                columns: new[] { "NegocioId", "DetalleVentaId" });

            migrationBuilder.CreateIndex(
                name: "IX_Movimientos_NegocioId_MovimientoOrigenId",
                table: "Movimientos",
                columns: new[] { "NegocioId", "MovimientoOrigenId" });

            migrationBuilder.AddCheckConstraint(
                name: "ck_movimiento_salida_venta",
                table: "Movimientos",
                sql: "\"Tipo\" <> 'SalidaVenta' OR (\"Cantidad\" < 0 AND \"DetalleVentaId\" IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesVenta_NegocioId_VarianteProductoId",
                table: "DetallesVenta",
                columns: new[] { "NegocioId", "VarianteProductoId" });

            migrationBuilder.CreateIndex(
                name: "IX_DetallesVenta_NegocioId_VentaId",
                table: "DetallesVenta",
                columns: new[] { "NegocioId", "VentaId" });

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_CreadoPorUsuarioId",
                table: "Ventas",
                column: "CreadoPorUsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_NegocioId_ClienteId",
                table: "Ventas",
                columns: new[] { "NegocioId", "ClienteId" });

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_NegocioId_Fecha",
                table: "Ventas",
                columns: new[] { "NegocioId", "Fecha" });

            migrationBuilder.AddForeignKey(
                name: "FK_Movimientos_DetallesVenta_NegocioId_DetalleVentaId",
                table: "Movimientos",
                columns: new[] { "NegocioId", "DetalleVentaId" },
                principalTable: "DetallesVenta",
                principalColumns: new[] { "NegocioId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Movimientos_Movimientos_NegocioId_MovimientoOrigenId",
                table: "Movimientos",
                columns: new[] { "NegocioId", "MovimientoOrigenId" },
                principalTable: "Movimientos",
                principalColumns: new[] { "NegocioId", "Id" },
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Movimientos_DetallesVenta_NegocioId_DetalleVentaId",
                table: "Movimientos");

            migrationBuilder.DropForeignKey(
                name: "FK_Movimientos_Movimientos_NegocioId_MovimientoOrigenId",
                table: "Movimientos");

            migrationBuilder.DropTable(
                name: "DetallesVenta");

            migrationBuilder.DropTable(
                name: "Ventas");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Movimientos_NegocioId_Id",
                table: "Movimientos");

            migrationBuilder.DropIndex(
                name: "IX_Movimientos_DetalleVentaId",
                table: "Movimientos");

            migrationBuilder.DropIndex(
                name: "IX_Movimientos_MovimientoOrigenId",
                table: "Movimientos");

            migrationBuilder.DropIndex(
                name: "IX_Movimientos_NegocioId_DetalleVentaId",
                table: "Movimientos");

            migrationBuilder.DropIndex(
                name: "IX_Movimientos_NegocioId_MovimientoOrigenId",
                table: "Movimientos");

            migrationBuilder.DropCheckConstraint(
                name: "ck_movimiento_salida_venta",
                table: "Movimientos");

            migrationBuilder.DropColumn(
                name: "DetalleVentaId",
                table: "Movimientos");

            migrationBuilder.DropColumn(
                name: "MovimientoOrigenId",
                table: "Movimientos");
        }
    }
}
