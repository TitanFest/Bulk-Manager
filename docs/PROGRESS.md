# Progreso

Última actualización: 2026-12-13.

## Hecho y comprobado
- Repositorio, estructura y PostgreSQL en Docker Compose.
- Entidades: `Negocio` (con Bulk y Bulk Women sembrados), `Categoria`, `Producto` y `VarianteProducto`, con claves foráneas compuestas por negocio.
- Identidad: login/logout/`me` por cookie y usuario de desarrollo.
- Política `AccesoNegocio`: comprobada con 401 (sin sesión) y 403 (sin acceso).
- `GET` y `POST` de categorías por negocio.
- `GET` y `POST` de productos con variantes (probado creando una camiseta con 3 variantes).
- Frontend: login, selector de negocio y lista de categorías.
- `Proveedor` por negocio con `GET` y `POST` (probado con dos proveedores en Bulk).

## Pendiente
- Pantalla de productos en el frontend.
- Compras y lotes.
- Inventario (movimientos).
- Clientes, ventas y pagos parciales.
- Caja, gastos y retiros.
- Dashboard y reportes.
- Pruebas automáticas (aislamiento entre negocios, stock, pagos).
- Despliegue en VPS y backups.

## Deuda conocida
- Cambiar la clave del usuario de desarrollo (se compartió en un chat).
- Advertencias NU1902/NU1903 por una dependencia de las herramientas de EF.
- Falta probar que un usuario con acceso solo a un negocio no pueda leer el otro (usuario de prueba adicional).

## Siguiente paso
Pantalla de productos en el frontend, o proveedores y compras (decidir).