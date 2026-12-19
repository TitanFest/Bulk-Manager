using BulkManager.Api.Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BulkManager.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<Usuario>(options)
{
    public DbSet<Negocio> Negocios => Set<Negocio>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<UsuarioNegocio> UsuariosNegocios => Set<UsuarioNegocio>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<VarianteProducto> Variantes => Set<VarianteProducto>();
    public DbSet<Proveedor> Proveedores => Set<Proveedor>();
    public DbSet<CompraProveedor> Compras => Set<CompraProveedor>();
    public DbSet<DetalleCompra> DetallesCompra => Set<DetalleCompra>();
    public DbSet<MovimientoInventario> Movimientos => Set<MovimientoInventario>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<DetalleVenta> DetallesVenta => Set<DetalleVenta>();
    public DbSet<PagoVenta> PagosVenta => Set<PagoVenta>();
    public DbSet<Cuenta> Cuentas => Set<Cuenta>();
    public DbSet<MovimientoCaja> MovimientosCaja => Set<MovimientoCaja>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Obligatorio con Identity: configura sus tablas
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>(e =>
        {
            e.Property(u => u.NombreCompleto).HasMaxLength(150).IsRequired();
        });

        modelBuilder.Entity<Negocio>(e =>
        {
            e.Property(n => n.Nombre).HasMaxLength(100).IsRequired();
            e.HasIndex(n => n.Nombre).IsUnique();

            e.HasData(
                new Negocio { Id = 1, Nombre = "Bulk", Activo = true, CreadoEn = new DateTime(2026, 12, 8, 0, 0, 0, DateTimeKind.Utc) },
                new Negocio { Id = 2, Nombre = "Bulk Women", Activo = true, CreadoEn = new DateTime(2026, 12, 8, 0, 0, 0, DateTimeKind.Utc) }
            );
        });

        modelBuilder.Entity<Categoria>(e =>
        {
            e.Property(c => c.Nombre).HasMaxLength(100).IsRequired();

            // Un negocio no puede repetir el nombre de una categoría,
            // pero dos negocios distintos sí pueden tener la misma.
            e.HasIndex(c => new { c.NegocioId, c.Nombre }).IsUnique();

            // Clave alterna: permite que otras tablas referencien (NegocioId, Id)
            // y así la base de datos impida mezclar negocios.
            e.HasAlternateKey(c => new { c.NegocioId, c.Id });

            e.HasOne(c => c.Negocio)
                .WithMany()
                .HasForeignKey(c => c.NegocioId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<UsuarioNegocio>(e =>
        {
            // Clave compuesta: un usuario solo puede tener un rol por negocio
            e.HasKey(un => new { un.UsuarioId, un.NegocioId });

            e.Property(un => un.Rol).HasConversion<string>().HasMaxLength(20);

            e.HasOne(un => un.Usuario)
                .WithMany()
                .HasForeignKey(un => un.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(un => un.Negocio)
                .WithMany()
                .HasForeignKey(un => un.NegocioId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Producto>(e =>
        {
            e.Property(p => p.Nombre).HasMaxLength(150).IsRequired();
            e.Property(p => p.Descripcion).HasMaxLength(500);

            e.HasAlternateKey(p => new { p.NegocioId, p.Id });

            e.HasOne(p => p.Negocio)
                .WithMany()
                .HasForeignKey(p => p.NegocioId)
                .OnDelete(DeleteBehavior.Restrict);

            // La categoría debe ser del mismo negocio que el producto
            e.HasOne(p => p.Categoria)
                .WithMany()
                .HasForeignKey(p => new { p.NegocioId, p.CategoriaId })
                .HasPrincipalKey(c => new { c.NegocioId, c.Id })
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<VarianteProducto>(e =>
        {
            e.Property(v => v.Talla).HasMaxLength(20).IsRequired();
            e.Property(v => v.Color).HasMaxLength(50).IsRequired();
            e.Property(v => v.Sku).HasMaxLength(50);

            // Dinero: siempre decimal exacto, nunca float
            e.Property(v => v.PrecioVenta).HasPrecision(18, 2);

            // Una misma combinación talla + color no se repite dentro de un producto
            e.HasIndex(v => new { v.ProductoId, v.Talla, v.Color }).IsUnique();

            // El SKU, si existe, es único dentro del negocio
            e.HasIndex(v => new { v.NegocioId, v.Sku }).IsUnique();

            // Para que los detalles de compra, venta y movimientos referencien (NegocioId, Id)
            e.HasAlternateKey(v => new { v.NegocioId, v.Id });

            // La variante debe ser del mismo negocio que su producto
            e.HasOne(v => v.Producto)
                .WithMany(p => p.Variantes)
                .HasForeignKey(v => new { v.NegocioId, v.ProductoId })
                .HasPrincipalKey(p => new { p.NegocioId, p.Id })
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Proveedor>(e =>
        {
            e.Property(p => p.Nombre).HasMaxLength(150).IsRequired();
            e.Property(p => p.Telefono).HasMaxLength(30);
            e.Property(p => p.Notas).HasMaxLength(500);

            // Un negocio no repite el nombre de un proveedor
            e.HasIndex(p => new { p.NegocioId, p.Nombre }).IsUnique();

            // Para que las compras y movimientos puedan referenciar (NegocioId, Id)
            e.HasAlternateKey(p => new { p.NegocioId, p.Id });

            e.HasOne(p => p.Negocio)
                .WithMany()
                .HasForeignKey(p => p.NegocioId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CompraProveedor>(e =>
        {
            e.Property(c => c.Notas).HasMaxLength(500);
            e.Property(c => c.Estado).HasConversion<string>().HasMaxLength(20);
            e.Property(c => c.CostoEnvio).HasPrecision(18, 2);

            // La base de datos rechaza un domicilio negativo
            e.ToTable(t => t.HasCheckConstraint("ck_compra_costo_envio", "\"CostoEnvio\" >= 0"));

            e.HasAlternateKey(c => new { c.NegocioId, c.Id });

            // El proveedor debe ser del mismo negocio que la compra
            e.HasOne(c => c.Proveedor)
                .WithMany()
                .HasForeignKey(c => new { c.NegocioId, c.ProveedorId })
                .HasPrincipalKey(p => new { p.NegocioId, p.Id })
                .OnDelete(DeleteBehavior.Restrict);

            // Trazabilidad: quién registró la compra
            e.HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(c => c.CreadoPorUsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DetalleCompra>(e =>
        {
            e.Property(d => d.CostoUnitario).HasPrecision(18, 2);

            // La base de datos rechaza cantidades o costos absurdos
            e.ToTable(t =>
            {
                t.HasCheckConstraint("ck_detalle_compra_cantidad", "\"Cantidad\" > 0");
                t.HasCheckConstraint("ck_detalle_compra_costo", "\"CostoUnitario\" >= 0");
            });

            // Para que los movimientos de inventario referencien (NegocioId, Id) del lote
            e.HasAlternateKey(d => new { d.NegocioId, d.Id });

            // La compra y la variante deben ser del mismo negocio que el detalle
            e.HasOne(d => d.CompraProveedor)
                .WithMany(c => c.Detalles)
                .HasForeignKey(d => new { d.NegocioId, d.CompraProveedorId })
                .HasPrincipalKey(c => new { c.NegocioId, c.Id })
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(d => d.VarianteProducto)
                .WithMany()
                .HasForeignKey(d => new { d.NegocioId, d.VarianteProductoId })
                .HasPrincipalKey(v => new { v.NegocioId, v.Id })
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MovimientoInventario>(e =>
        {
            e.Property(m => m.Tipo).HasConversion<string>().HasMaxLength(30);
            e.Property(m => m.CostoUnitario).HasPrecision(18, 2);
            e.Property(m => m.Motivo).HasMaxLength(300);

            // La base de datos rechaza movimientos vacíos, costos negativos
            // y salidas de venta sin línea de venta o con cantidad positiva
            e.ToTable(t =>
            {
                t.HasCheckConstraint("ck_movimiento_cantidad", "\"Cantidad\" <> 0");
                t.HasCheckConstraint("ck_movimiento_costo",
                    "\"CostoUnitario\" IS NULL OR \"CostoUnitario\" >= 0");
                t.HasCheckConstraint("ck_movimiento_salida_venta",
                    "\"Tipo\" <> 'SalidaVenta' OR (\"Cantidad\" < 0 AND \"DetalleVentaId\" IS NOT NULL)");
            });

            // Para que otros movimientos (salidas del inventario inicial) referencien (NegocioId, Id)
            e.HasAlternateKey(m => new { m.NegocioId, m.Id });

            // Para calcular el stock de una variante rápidamente
            e.HasIndex(m => new { m.NegocioId, m.VarianteProductoId });
            e.HasIndex(m => m.DetalleCompraId);
            e.HasIndex(m => m.DetalleVentaId);
            e.HasIndex(m => m.MovimientoOrigenId);

            // La variante debe ser del mismo negocio que el movimiento
            e.HasOne(m => m.VarianteProducto)
                .WithMany()
                .HasForeignKey(m => new { m.NegocioId, m.VarianteProductoId })
                .HasPrincipalKey(v => new { v.NegocioId, v.Id })
                .OnDelete(DeleteBehavior.Restrict);

            // El lote (línea de compra), si existe, debe ser del mismo negocio
            e.HasOne(m => m.DetalleCompra)
                .WithMany()
                .HasForeignKey(m => new { m.NegocioId, m.DetalleCompraId })
                .HasPrincipalKey(d => new { d.NegocioId, d.Id })
                .OnDelete(DeleteBehavior.Restrict);

            // La línea de venta, si existe, debe ser del mismo negocio
            e.HasOne(m => m.DetalleVenta)
                .WithMany()
                .HasForeignKey(m => new { m.NegocioId, m.DetalleVentaId })
                .HasPrincipalKey(d => new { d.NegocioId, d.Id })
                .OnDelete(DeleteBehavior.Restrict);

            // El movimiento de origen (inventario inicial), si existe, debe ser del mismo negocio
            e.HasOne(m => m.MovimientoOrigen)
                .WithMany()
                .HasForeignKey(m => new { m.NegocioId, m.MovimientoOrigenId })
                .HasPrincipalKey(m => new { m.NegocioId, m.Id })
                .OnDelete(DeleteBehavior.Restrict);

            // El proveedor (solo en inventario inicial), si existe, debe ser del mismo negocio
            e.HasOne(m => m.Proveedor)
                .WithMany()
                .HasForeignKey(m => new { m.NegocioId, m.ProveedorId })
                .HasPrincipalKey(p => new { p.NegocioId, p.Id })
                .OnDelete(DeleteBehavior.Restrict);

            // Trazabilidad: quién hizo el movimiento
            e.HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(m => m.CreadoPorUsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Cliente>(e =>
        {
            e.Property(c => c.Nombre).HasMaxLength(150).IsRequired();
            e.Property(c => c.Documento).HasMaxLength(20);
            e.Property(c => c.Telefono).HasMaxLength(30);
            e.Property(c => c.Notas).HasMaxLength(500);

            // Dos clientes pueden llamarse igual (dos "Juan"): el nombre no es único
            e.HasIndex(c => new { c.NegocioId, c.Nombre });

            // El documento, si existe, no se repite dentro del negocio
            // (PostgreSQL permite varios valores vacíos en un índice único)
            e.HasIndex(c => new { c.NegocioId, c.Documento }).IsUnique();

            // Para que las ventas puedan referenciar (NegocioId, Id)
            e.HasAlternateKey(c => new { c.NegocioId, c.Id });

            e.HasOne(c => c.Negocio)
                .WithMany()
                .HasForeignKey(c => c.NegocioId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Cuenta>(e =>
        {
            e.Property(c => c.Nombre).HasMaxLength(50).IsRequired();
            e.Property(c => c.Tipo).HasConversion<string>().HasMaxLength(20);

            // El nombre no se repite dentro del negocio
            e.HasIndex(c => new { c.NegocioId, c.Nombre }).IsUnique();

            // Para que los pagos y los movimientos de caja referencien (NegocioId, Id)
            e.HasAlternateKey(c => new { c.NegocioId, c.Id });

            e.HasOne(c => c.Negocio)
                .WithMany()
                .HasForeignKey(c => c.NegocioId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Venta>(e =>
        {
            e.Property(v => v.Notas).HasMaxLength(500);
            e.Property(v => v.Estado).HasConversion<string>().HasMaxLength(20);
            e.Property(v => v.TipoDescuento).HasConversion<string>().HasMaxLength(20);
            e.Property(v => v.ValorDescuento).HasPrecision(18, 2);
            e.Property(v => v.MotivoDescuento).HasMaxLength(300);

            // La base de datos rechaza descuentos negativos o porcentajes mayores a 100
            e.ToTable(t =>
            {
                t.HasCheckConstraint("ck_venta_descuento", "\"ValorDescuento\" >= 0");
                t.HasCheckConstraint("ck_venta_descuento_porcentaje",
                    "\"TipoDescuento\" <> 'Porcentaje' OR \"ValorDescuento\" <= 100");
            });

            e.HasIndex(v => new { v.NegocioId, v.Fecha });
            e.HasIndex(v => new { v.NegocioId, v.ClienteId });

            // Para que las líneas y los pagos referencien (NegocioId, Id)
            e.HasAlternateKey(v => new { v.NegocioId, v.Id });

            // El cliente, si existe, debe ser del mismo negocio que la venta
            e.HasOne(v => v.Cliente)
                .WithMany()
                .HasForeignKey(v => new { v.NegocioId, v.ClienteId })
                .HasPrincipalKey(c => new { c.NegocioId, c.Id })
                .OnDelete(DeleteBehavior.Restrict);

            // Trazabilidad: quién registró la venta
            e.HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(v => v.CreadoPorUsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DetalleVenta>(e =>
        {
            e.Property(d => d.PrecioLista).HasPrecision(18, 2);
            e.Property(d => d.TipoDescuento).HasConversion<string>().HasMaxLength(20);
            e.Property(d => d.ValorDescuento).HasPrecision(18, 2);
            e.Property(d => d.MotivoDescuento).HasMaxLength(300);
            e.Property(d => d.PrecioFinalUnitario).HasPrecision(18, 2);
            e.Property(d => d.DescuentoVentaAsignado).HasPrecision(18, 2);

            // La base de datos rechaza cantidades, precios y descuentos absurdos
            e.ToTable(t =>
            {
                t.HasCheckConstraint("ck_detalle_venta_cantidad", "\"Cantidad\" > 0");
                t.HasCheckConstraint("ck_detalle_venta_precio_lista", "\"PrecioLista\" >= 0");
                t.HasCheckConstraint("ck_detalle_venta_precio_final", "\"PrecioFinalUnitario\" >= 0");
                t.HasCheckConstraint("ck_detalle_venta_descuento", "\"ValorDescuento\" >= 0");
                t.HasCheckConstraint("ck_detalle_venta_descuento_porcentaje",
                    "\"TipoDescuento\" <> 'Porcentaje' OR \"ValorDescuento\" <= 100");
                t.HasCheckConstraint("ck_detalle_venta_descuento_asignado", "\"DescuentoVentaAsignado\" >= 0");
            });

            // Para que los movimientos de salida referencien (NegocioId, Id) de la línea
            e.HasAlternateKey(d => new { d.NegocioId, d.Id });

            // La venta y la variante deben ser del mismo negocio que la línea
            e.HasOne(d => d.Venta)
                .WithMany(v => v.Detalles)
                .HasForeignKey(d => new { d.NegocioId, d.VentaId })
                .HasPrincipalKey(v => new { v.NegocioId, v.Id })
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(d => d.VarianteProducto)
                .WithMany()
                .HasForeignKey(d => new { d.NegocioId, d.VarianteProductoId })
                .HasPrincipalKey(v => new { v.NegocioId, v.Id })
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PagoVenta>(e =>
        {
            e.Property(p => p.Monto).HasPrecision(18, 2);
            e.Property(p => p.Metodo).HasConversion<string>().HasMaxLength(20);
            e.Property(p => p.Notas).HasMaxLength(300);

            // La base de datos rechaza pagos en cero o negativos
            e.ToTable(t =>
            {
                t.HasCheckConstraint("ck_pago_venta_monto", "\"Monto\" > 0");

                // Un pago "Otro" no entra a ninguna cuenta
                t.HasCheckConstraint("ck_pago_venta_otro_sin_cuenta",
                    "\"Metodo\" <> 'Otro' OR \"CuentaId\" IS NULL");
            });

            // Para sumar rápidamente los pagos de una venta
            e.HasIndex(p => new { p.NegocioId, p.VentaId });

            // Para que la caja pueda referenciar (NegocioId, Id) más adelante
            e.HasAlternateKey(p => new { p.NegocioId, p.Id });

            // La venta debe ser del mismo negocio que el pago
            e.HasOne(p => p.Venta)
                .WithMany()
                .HasForeignKey(p => new { p.NegocioId, p.VentaId })
                .HasPrincipalKey(v => new { v.NegocioId, v.Id })
                .OnDelete(DeleteBehavior.Restrict);

            // La cuenta, si existe, debe ser del mismo negocio que el pago
            e.HasOne(p => p.Cuenta)
                .WithMany()
                .HasForeignKey(p => new { p.NegocioId, p.CuentaId })
                .HasPrincipalKey(c => new { c.NegocioId, c.Id })
                .OnDelete(DeleteBehavior.Restrict);

            // Trazabilidad: quién registró el pago
            e.HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(p => p.CreadoPorUsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MovimientoCaja>(e =>
        {
            e.Property(m => m.Tipo).HasConversion<string>().HasMaxLength(30);
            e.Property(m => m.Monto).HasPrecision(18, 2);
            e.Property(m => m.Motivo).HasMaxLength(300);

            e.ToTable(t =>
            {
                t.HasCheckConstraint("ck_movcaja_monto", "\"Monto\" <> 0");

                // El signo del monto debe coincidir con el tipo
                t.HasCheckConstraint("ck_movcaja_signo",
                    "(\"Tipo\" IN ('SaldoInicial', 'CobroVenta', 'Aporte', 'TransferenciaEntrada') AND \"Monto\" > 0) " +
                    "OR (\"Tipo\" IN ('Retiro', 'TransferenciaSalida') AND \"Monto\" < 0) " +
                    "OR \"Tipo\" IN ('Ajuste', 'Anulacion')");

                // Cada tipo usa solo las referencias que le corresponden
                t.HasCheckConstraint("ck_movcaja_pago",
                    "(\"Tipo\" = 'CobroVenta') = (\"PagoVentaId\" IS NOT NULL)");
                t.HasCheckConstraint("ck_movcaja_transferencia",
                    "(\"Tipo\" IN ('TransferenciaEntrada', 'TransferenciaSalida')) = (\"TransferenciaId\" IS NOT NULL)");
                t.HasCheckConstraint("ck_movcaja_anulacion",
                    "(\"Tipo\" = 'Anulacion') = (\"AnulaMovimientoId\" IS NOT NULL)");

                // Un ajuste siempre explica por qué
                t.HasCheckConstraint("ck_movcaja_ajuste_motivo",
                    "\"Tipo\" <> 'Ajuste' OR (\"Motivo\" IS NOT NULL AND \"Motivo\" <> '')");
            });

            // Para que otros movimientos (las anulaciones) referencien (NegocioId, Id)
            e.HasAlternateKey(m => new { m.NegocioId, m.Id });

            // Un pago de venta tiene como máximo un movimiento de caja
            e.HasIndex(m => m.PagoVentaId).IsUnique();

            // Un movimiento se anula una sola vez
            e.HasIndex(m => m.AnulaMovimientoId).IsUnique();

            // Solo un saldo inicial por cuenta
            e.HasIndex(m => m.CuentaId).IsUnique().HasFilter("\"Tipo\" = 'SaldoInicial'");

            // Para calcular el saldo de una cuenta rápidamente
            e.HasIndex(m => new { m.NegocioId, m.CuentaId });
            e.HasIndex(m => m.TransferenciaId);

            // La cuenta debe ser del mismo negocio que el movimiento
            e.HasOne(m => m.Cuenta)
                .WithMany()
                .HasForeignKey(m => new { m.NegocioId, m.CuentaId })
                .HasPrincipalKey(c => new { c.NegocioId, c.Id })
                .OnDelete(DeleteBehavior.Restrict);

            // El pago de venta, si existe, debe ser del mismo negocio
            e.HasOne(m => m.PagoVenta)
                .WithMany()
                .HasForeignKey(m => new { m.NegocioId, m.PagoVentaId })
                .HasPrincipalKey(p => new { p.NegocioId, p.Id })
                .OnDelete(DeleteBehavior.Restrict);

            // El movimiento anulado, si existe, debe ser del mismo negocio
            e.HasOne(m => m.AnulaMovimiento)
                .WithMany()
                .HasForeignKey(m => new { m.NegocioId, m.AnulaMovimientoId })
                .HasPrincipalKey(m => new { m.NegocioId, m.Id })
                .OnDelete(DeleteBehavior.Restrict);

            // Trazabilidad: quién hizo el movimiento
            e.HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(m => m.CreadoPorUsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}