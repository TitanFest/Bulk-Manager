using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace BulkManager.Api.Migrations
{
    /// <inheritdoc />
    public partial class CrearProductosYVariantes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddUniqueConstraint(
                name: "AK_Categorias_NegocioId_Id",
                table: "Categorias",
                columns: new[] { "NegocioId", "Id" });

            migrationBuilder.CreateTable(
                name: "Productos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NegocioId = table.Column<int>(type: "integer", nullable: false),
                    CategoriaId = table.Column<int>(type: "integer", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Productos", x => x.Id);
                    table.UniqueConstraint("AK_Productos_NegocioId_Id", x => new { x.NegocioId, x.Id });
                    table.ForeignKey(
                        name: "FK_Productos_Categorias_NegocioId_CategoriaId",
                        columns: x => new { x.NegocioId, x.CategoriaId },
                        principalTable: "Categorias",
                        principalColumns: new[] { "NegocioId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Productos_Negocios_NegocioId",
                        column: x => x.NegocioId,
                        principalTable: "Negocios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Variantes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NegocioId = table.Column<int>(type: "integer", nullable: false),
                    ProductoId = table.Column<int>(type: "integer", nullable: false),
                    Sku = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Talla = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Color = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    PrecioVenta = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Activa = table.Column<bool>(type: "boolean", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Variantes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Variantes_Productos_NegocioId_ProductoId",
                        columns: x => new { x.NegocioId, x.ProductoId },
                        principalTable: "Productos",
                        principalColumns: new[] { "NegocioId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Productos_NegocioId_CategoriaId",
                table: "Productos",
                columns: new[] { "NegocioId", "CategoriaId" });

            migrationBuilder.CreateIndex(
                name: "IX_Variantes_NegocioId_ProductoId",
                table: "Variantes",
                columns: new[] { "NegocioId", "ProductoId" });

            migrationBuilder.CreateIndex(
                name: "IX_Variantes_NegocioId_Sku",
                table: "Variantes",
                columns: new[] { "NegocioId", "Sku" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Variantes_ProductoId_Talla_Color",
                table: "Variantes",
                columns: new[] { "ProductoId", "Talla", "Color" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Variantes");

            migrationBuilder.DropTable(
                name: "Productos");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Categorias_NegocioId_Id",
                table: "Categorias");
        }
    }
}
