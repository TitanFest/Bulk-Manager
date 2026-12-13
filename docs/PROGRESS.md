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
- Compras a proveedores (`CompraProveedor` y `DetalleCompra`) con `GET` y `POST`, probado con una compra de 2 líneas (total 380.000). Restricciones en la base de datos: cantidad > 0 y costo >= 0.
- Compras con estados (`Pedida`, `Recibida`, `NoRecibida`, `Cancelada`, `Anulada`). `POST .../compras/{id}/recibir` comprobado: suma al inventario una entrada por línea (lote) y rechaza recibir dos veces la misma compra.
- Tabla de movimientos de inventario (`MovimientoInventario`), incluido tipo `InventarioInicial` (aún sin endpoint).

## Pendiente
- Pantalla de productos en el frontend.
- Consulta de stock (suma de movimientos) por variante y por lote/proveedor.
- Inventario inicial y ajustes de stock con confirmación extra.
- Compras: marcar `NoRecibida` y `Cancelada` (el efecto en dinero llega con caja), y anulación.
- Pagos a proveedores (deuda por compra).
- Pagos a proveedores (deuda por compra).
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

## Reglas de negocio por implementar
- Los dueños pueden corregir el stock mediante ajustes (con motivo y confirmación extra); nunca se edita el número directamente.
- Carga de inventario inicial (costo y proveedor opcionales: si no se saben, quedan sin dato, no en cero) y saldo inicial de caja.
- Pedido no recibido (robo/extravío): el dinero se da por perdido. Pedido cancelado: el dinero se devuelve.
- Módulo financiero: rendimiento por día, mes y año, por prenda y por categoría, con gráficos.