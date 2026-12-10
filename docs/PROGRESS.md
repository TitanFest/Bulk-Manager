# Progreso

Última actualización: 2026-12-10.

## Hecho y comprobado
- Repositorio, estructura y PostgreSQL en Docker Compose.
- Entidades: `Negocio` (con Bulk y Bulk Women sembrados), `Categoria`.
- Identidad: login/logout/`me` por cookie y usuario de desarrollo.
- Política `AccesoNegocio`: comprobada con 401 (sin sesión) y 403 (sin acceso).
- `GET` y `POST` de categorías por negocio.
- Frontend: login, selector de negocio y lista de categorías.
- Entidades `Producto` y `VarianteProducto` migradas a la base de datos.

## Hecho pero sin probar
- `ProductosController` (listar y crear producto con variantes): compila, falta probarlo y subirlo.

## Pendiente
- Pantalla de productos en el frontend.
- Proveedores, compras y lotes.
- Inventario (movimientos).
- Clientes, ventas y pagos parciales.
- Caja, gastos y retiros.
- Dashboard y reportes.
- Pruebas automáticas (aislamiento entre negocios, stock, pagos).
- Despliegue en VPS y backups.

## Deuda conocida
- Cambiar la clave del usuario de desarrollo (se compartió en un chat).
- Advertencias NU1902/NU1903 por una dependencia de las herramientas de EF.

## Siguiente paso
Probar `ProductosController` con sesión iniciada y hacer su commit.