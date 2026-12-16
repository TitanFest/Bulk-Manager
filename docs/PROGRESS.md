# Progreso

Última actualización: 2026-12-16.

## Hecho y comprobado
- Pagos y abonos de ventas (`GET` y `POST .../ventas/{id}/pagos`, `POST .../pagos/{id}/anular`): el saldo se calcula (total cobrado − pagos no anulados), no se permite pagar más que el saldo ni pagar una venta anulada, y un pago no se edita ni se borra, se anula. Comprobado con abonos parciales, exceso de saldo y doble anulación.
- Repositorio, estructura y PostgreSQL en Docker Compose.
- Entidades `Negocio` (con Bulk y Bulk Women sembrados), `Categoria`, `Producto` y `VarianteProducto`, con claves foráneas compuestas por negocio.
- Identidad: login/logout/`me` por cookie y usuario de desarrollo.
- Política `AccesoNegocio`: comprobada con 401 (sin sesión) y 403 (sin acceso).
- `GET` y `POST` de categorías, productos con variantes, proveedores y compras, todos por negocio.
- Compras con estados (`Pedida`, `Recibida`, `NoRecibida`, `Cancelada`, `Anulada`). `POST .../compras/{id}/recibir` comprobado: crea una entrada de inventario por línea (lote) y rechaza recibir dos veces la misma compra.
- Inventario: tabla de movimientos y consulta de stock `GET .../inventario` (stock por variante y desglose por lote con proveedor y costo).
- Inventario inicial (`POST .../inventario/inicial`, una vez por variante, costo y proveedor opcionales) y ajustes de stock (`POST .../inventario/ajustes`, motivo obligatorio, confirmación exigida por el servidor, sin stock negativo). Comprobados con 6 casos.
- Frontend: login, selector de negocio y lista de categorías, con manejo de errores de red.
- Restos de la plantilla eliminados.
- Clientes por negocio (`GET` y `POST`). El documento (cédula, NIT u otro) es opcional, se normaliza sin puntos ni espacios y es único dentro del negocio. El nombre no es único (pueden existir dos clientes con el mismo nombre). Comprobado con 5 casos.
- Domicilio en las compras (`CostoEnvio`): se indica al crear la compra o al recibirla, y se reparte en partes iguales entre las prendas del pedido. El listado de compras muestra el costo real por prenda (`CostoRealUnitario` = costo del proveedor + su parte del domicilio). Comprobado con un pedido de 10 prendas.
- Ventas (`GET` y `POST .../ventas`): líneas con precio de lista, descuento por línea y descuento sobre el total (en valor o porcentaje, repartido entre las líneas sin perder pesos), cliente opcional y salida de stock FIFO en una transacción serializable. Cada salida guarda el lote de origen y su costo real (con domicilio). Se devuelve la ganancia por línea y por venta; si el costo es desconocido, queda `null`. Comprobado: venta desde dos lotes, descuentos, prenda sin costo, stock insuficiente (409) y descuento inválido (400).


## Pendiente
- Registrar pagos al crear la venta, y exigir cliente cuando quede saldo pendiente.
- Historial por cliente: sus compras y las ventas en las que debe dinero.
- Anular una venta (devuelve el stock con movimientos `AnulacionVenta`).
- Pruebas automáticas del `AsignadorDeLotes` y de la repartición de descuentos.
- Historial por cliente (compras y deudas por venta), cuando existan las ventas.
- Ventas con líneas: descuento de stock, descuentos por valor o porcentaje, precio de lista, precio final cobrado y costo del lote guardados como foto.
- Pagos y abonos de ventas (saldo calculado, no guardado).
- Mostrar el inventario inicial (con proveedor y costo, si se conocen) como lote en la consulta de stock.
- Compras: marcar `NoRecibida` y `Cancelada` (el efecto en dinero llega con caja) y anulación.
- Pagos a proveedores (deuda por compra).
- Saldo inicial de caja, caja, gastos y retiros.
- Pantallas del frontend: productos, proveedores, compras, inventario, clientes y ventas.
- Dashboard y reportes (módulo financiero).
- Pruebas automáticas (aislamiento entre negocios, stock, pagos).
- Despliegue en VPS y backups.

## Deuda conocida
- Cambiar la clave del usuario de desarrollo (se compartió en un chat).
- SonarCloud: confirmar que la alerta de "request forgery" en `App.tsx` quedó marcada como falso positivo y que el Quality Gate pasa.
- Refactor: `AppDbContext.cs` supera las 250 líneas; evaluar dividirlo en una configuración por entidad (`IEntityTypeConfiguration<T>`), sin cambiar el modelo ni crear migración.
- Advertencias NU1902/NU1903 por una dependencia de las herramientas de EF.
- `dotnet-ef` en 10.0.0 y el runtime en 10.0.16 (actualizar la herramienta).
- Falta probar que un usuario con acceso solo a un negocio no pueda leer el otro (usuario de prueba adicional).

## Siguiente paso
Pago inicial al crear la venta (cliente obligatorio si queda saldo) e historial de deudas por cliente.

## Reglas de negocio por implementar
- Los dueños son administradores: pueden aplicar descuentos libremente (no se restringe por rol).
- Los dueños pueden corregir el stock mediante ajustes (con motivo y confirmación extra); nunca se edita el número directamente.
- Carga de inventario inicial (costo y proveedor opcionales: si no se saben, quedan sin dato, no en cero) y saldo inicial de caja.
- Pedido no recibido (robo o extravío): el dinero se da por perdido. Pedido cancelado: el dinero se devuelve.
- Ventas:
  - Se puede ver, por cliente, qué ha comprado y en qué venta concreta debe dinero.
  - Pagos parciales (abonos) que se suman hasta saldar la venta; el cliente es obligatorio cuando queda saldo pendiente.
  - Descuento por línea, en valor o en porcentaje, con motivo opcional; la venta registra el precio realmente cobrado.
  - Cada línea guarda como foto: precio de lista, descuento, precio final y costo unitario del lote. Ganancia de la línea = (precio final − costo) × cantidad; la de la venta es la suma de sus líneas.
  - Si el costo es desconocido (inventario inicial sin costo), la ganancia queda como desconocida, no como si todo fuera ganancia.
- Módulo financiero: rendimiento por día, mes y año, por prenda y por categoría, con gráficos.