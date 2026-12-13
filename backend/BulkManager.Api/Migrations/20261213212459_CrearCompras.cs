using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace BulkManager.Api.Migrations
{
    /// <inheritdoc />
    public partial class CrearCompras : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddUniqueConstraint(
                name: "AK_Variantes_NegocioId_Id",
                table: "Variantes",
                columns: new[] { "NegocioId", "Id" });

            migrationBuilder.CreateTable(
                name: "Compras",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NegocioId = table.Column<int>(type: "integer", nullable: false),
                    ProveedorId = table.Column<int>(type: "integer", nullable: false),
                    Fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    Notas = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CreadoPorUsuarioId = table.Column<string>(type: "text", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Compras", x => x.Id);
                    table.UniqueConstraint("AK_Compras_NegocioId_Id", x => new { x.NegocioId, x.Id });
                    table.ForeignKey(
                        name: "FK_Compras_AspNetUsers_CreadoPorUsuarioId",
                        column: x => x.CreadoPorUsuarioId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Compras_Proveedores_NegocioId_ProveedorId",
                        columns: x => new { x.NegocioId, x.ProveedorId },
                        principalTable: "Proveedores",
                        principalColumns: new[] { "NegocioId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DetallesCompra",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NegocioId = table.Column<int>(type: "integer", nullable: false),
                    CompraProveedorId = table.Column<int>(type: "integer", nullable: false),
                    VarianteProductoId = table.Column<int>(type: "integer", nullable: false),
                    Cantidad = table.Column<int>(type: "integer", nullable: false),
                    CostoUnitario = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetallesCompra", x => x.Id);
                    table.CheckConstraint("ck_detalle_compra_cantidad", "\"Cantidad\" > 0");
                    table.CheckConstraint("ck_detalle_compra_costo", "\"CostoUnitario\" >= 0");
                    table.ForeignKey(
                        name: "FK_DetallesCompra_Compras_NegocioId_CompraProveedorId",
                        columns: x => new { x.NegocioId, x.CompraProveedorId },
                        principalTable: "Compras",
                        principalColumns: new[] { "NegocioId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DetallesCompra_Variantes_NegocioId_VarianteProductoId",
                        columns: x => new { x.NegocioId, x.VarianteProductoId },
                        principalTable: "Variantes",
                        principalColumns: new[] { "NegocioId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Compras_CreadoPorUsuarioId",
                table: "Compras",
                column: "CreadoPorUsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Compras_NegocioId_ProveedorId",
                table: "Compras",
                columns: new[] { "NegocioId", "ProveedorId" });

            migrationBuilder.CreateIndex(
                name: "IX_DetallesCompra_NegocioId_CompraProveedorId",
                table: "DetallesCompra",
                columns: new[] { "NegocioId", "CompraProveedorId" });

            migrationBuilder.CreateIndex(
                name: "IX_DetallesCompra_NegocioId_VarianteProductoId",
                table: "DetallesCompra",
                columns: new[] { "NegocioId", "VarianteProductoId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DetallesCompra");

            migrationBuilder.DropTable(
                name: "Compras");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Variantes_NegocioId_Id",
                table: "Variantes");
        }
    }
}
