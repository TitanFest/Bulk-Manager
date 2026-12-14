# Progreso

Última actualización: 2026-12-13.

## Hecho y comprobado
- Repositorio, estructura y PostgreSQL en Docker Compose.
- Entidades `Negocio` (con Bulk y Bulk Women sembrados), `Categoria`, `Producto` y `VarianteProducto`, con claves foráneas compuestas por negocio.
- Identidad: login/logout/`me` por cookie y usuario de desarrollo.
- Política `AccesoNegocio`: comprobada con 401 (sin sesión) y 403 (sin acceso).
- `GET` y `POST` de categorías, productos con variantes, proveedores y compras, todos por negocio.
- Compras con estados (`Pedida`, `Recibida`, `NoRecibida`, `Cancelada`, `Anulada`). `POST .../compras/{id}/recibir` comprobado: crea una entrada de inventario por línea (lote) y rechaza recibir dos veces la misma compra.
- Tabla de movimientos de inventario, con tipo `InventarioInicial` (aún sin endpoint).
- Frontend: login, selector de negocio y lista de categorías, con manejo de errores de red.
- Restos de la plantilla eliminados.
- Consulta de stock `GET .../inventario`: stock por variante y desglose por lote (proveedor, costo, unidades que quedan). Comprobado con la compra de prueba recibida.
- Inventario inicial (`POST .../inventario/inicial`, una vez por variante, costo y proveedor opcionales) y ajustes de stock (`POST .../inventario/ajustes`, con motivo obligatorio, confirmación exigida por el servidor y sin permitir stock negativo). Comprobados con 6 casos.

## Pendiente
- Mostrar el inventario inicial (con su proveedor y costo, si se conocen) como lote en la consulta de stock.
- Saldo inicial de caja.
- Compras: marcar `NoRecibida` y `Cancelada` (el efecto en dinero llega con caja) y anulación.
- Pagos a proveedores (deuda por compra).
- Pantallas del frontend: productos, proveedores, compras e inventario.
- Clientes, ventas y pagos parciales.
- Caja, gastos y retiros.
- Dashboard y reportes.
- Pruebas automáticas (aislamiento entre negocios, stock, pagos).
- Despliegue en VPS y backups.

## Deuda conocida
- Cambiar la clave del usuario de desarrollo (se compartió en un chat).
- SonarCloud: marcar como falso positivo la alerta de "request forgery" en `App.tsx` (con la justificación de `DECISIONS.md`) y confirmar que el Quality Gate pasa.
- Advertencias NU1902/NU1903 por una dependencia de las herramientas de EF.
- `dotnet-ef` en 10.0.0 y el runtime en 10.0.16 (actualizar la herramienta).
- Falta probar que un usuario con acceso solo a un negocio no pueda leer el otro (usuario de prueba adicional).

## Siguiente paso
Consulta de stock por variante y por lote.

## Reglas de negocio por implementar
- Los dueños pueden corregir el stock mediante ajustes (con motivo y confirmación extra); nunca se edita el número directamente.
- Carga de inventario inicial (costo y proveedor opcionales: si no se saben, quedan sin dato, no en cero) y saldo inicial de caja.
- Pedido no recibido (robo o extravío): el dinero se da por perdido. Pedido cancelado: el dinero se devuelve.
- Módulo financiero: rendimiento por día, mes y año, por prenda y por categoría, con gráficos.