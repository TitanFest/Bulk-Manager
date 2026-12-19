# Progreso

Última actualización: 2026-12-18 (revisada contra el código).

## Hecho y comprobado

- Repositorio, estructura y PostgreSQL en Docker Compose.
- Entidades `Negocio` (con Bulk y Bulk Women sembrados), `Categoria`, `Producto` y `VarianteProducto`, con claves foráneas compuestas por negocio.
- Identidad: login, logout, `me` y cambio de clave (`POST /api/auth/cambiar-clave`) por cookie, y usuario de desarrollo.
- Política `AccesoNegocio`: comprobada con 401 (sin sesión) y 403 (sin acceso).
- `GET` y `POST` de categorías, productos con variantes, proveedores y compras, todos por negocio.
- Compras con estados (`Pedida`, `Recibida`, `NoRecibida`, `Cancelada`, `Anulada`). Hoy solo está implementado el paso `Pedida` → `Recibida` (`POST .../compras/{id}/recibir`): crea una entrada de inventario por línea (lote) y rechaza recibir dos veces la misma compra.
- Domicilio en las compras (`CostoEnvio`): se indica al crear la compra o al recibirla, y se reparte en partes iguales entre las prendas del pedido. El listado muestra el costo real por prenda (`CostoRealUnitario`).
- Inventario: tabla de movimientos y consulta de stock `GET .../inventario` (stock por variante y desglose por lote de compra con proveedor y costo).
- Inventario inicial (`POST .../inventario/inicial`, una vez por variante, costo y proveedor opcionales) y ajustes de stock (`POST .../inventario/ajustes`, motivo obligatorio, confirmación exigida por el servidor, sin stock negativo).
- Clientes por negocio (`GET` y `POST`). El documento es opcional, se normaliza sin puntos ni espacios y es único dentro del negocio. El nombre no es único.
- - Historial por cliente (`GET .../clientes/{id}/historial`): datos del cliente, resumen (número de ventas, total comprado, total pagado y saldo pendiente) y la lista de sus ventas. Cada venta muestra el total a precio de lista, el descuento total (con su desglose entre descuento en prendas y descuento sobre el total), el total cobrado, lo pagado y el saldo, más el detalle por línea con precio de lista, descuento por prenda y precio final. Las ventas anuladas aparecen en la lista pero no cuentan en el resumen, y los pagos anulados no cuentan como pagados. Responde 404 si el cliente no es del negocio.
- Ventas (`GET` y `POST .../ventas`): líneas con precio de lista, descuento por línea y descuento sobre el total (en valor o porcentaje, repartido entre las líneas), cliente opcional y salida de stock FIFO en una transacción serializable. Cada salida guarda el lote de origen y su costo real (con domicilio). Se devuelve la ganancia por línea y por venta; si el costo es desconocido, queda `null`.
- Pagos y abonos de ventas (`GET` y `POST .../ventas/{id}/pagos`, `POST .../pagos/{id}/anular`): el saldo se calcula, no se permite pagar más que el saldo ni pagar una venta anulada, y un pago no se edita ni se borra, se anula.
- Pagos al crear la venta (campo opcional `pagos` en `POST .../ventas`, uno o varios, con la fecha de la venta): se guardan en la misma transacción que la venta y el stock. Las reglas viven en `ReglasDePago` (con pruebas): cada monto mayor que cero, la suma no puede superar el total y el cliente es obligatorio si queda saldo pendiente. La respuesta incluye `Pagado` y `Saldo`. Aún no generan movimientos de caja.
- Proyecto de pruebas `BulkManager.Tests` (xUnit) con pruebas de `AsignadorDeLotes.Asignar`: FIFO con varios lotes, stock insuficiente y cantidad exacta.
- `CalculadorDeDescuentos` (`Services/`): precio con descuento de línea, descuento sobre el total y repartición entre líneas, con pruebas. La repartición redondea hacia abajo y da los pesos sueltos a las líneas con mayor decimal, así la suma es exacta y ninguna línea queda con descuento negativo.
- Frontend: login, selector de negocio y lista de categorías, con manejo de errores de red. Es lo único que existe del frontend.
- Restos de la plantilla eliminados.

## Pendiente

- Anular una venta (devuelve el stock con movimientos `AnulacionVenta`).
- Compras: marcar `NoRecibida` y `Cancelada` (el efecto en dinero llega con caja) y anulación.
- Pagos a proveedores (deuda por compra).
- Saldo inicial de caja, caja, gastos y retiros.
- Mostrar el inventario inicial y los ajustes en el desglose por lote de `GET .../inventario`.
- Más pruebas automáticas: `CargarLotesAsync`, aislamiento entre negocios, stock y pagos.
- Pantallas del frontend: productos, proveedores, compras, inventario, clientes y ventas.
- Dashboard y reportes (módulo financiero).
- Despliegue en VPS y backups.

## Deuda conocida

### Seguridad

- Aplicar el rol (`Propietario` / `Empleado`): hoy solo se lee en `/me` y ningún endpoint lo exige. Hacerlo antes de crear usuarios empleados.
- `GET /api/negocios` no tiene `[Authorize]` y el frontend no lo usa: protegerlo o eliminarlo.
- Los usuarios solo se crean con el sembrador de desarrollo, que no corre en producción: falta una forma de crear las cuentas de los dueños para la beta.
- Antes de desplegar: cookie con `SecurePolicy` explícita y revisar `AllowedHosts`.

### Consistencia de datos

- `GET .../inventario` solo muestra lotes de compras recibidas y su `Quedan` ignora el inventario inicial y los ajustes, mientras que `AsignadorDeLotes` sí los considera. El `Stock` total puede no coincidir con la suma de los `Quedan`.
- El domicilio por prenda se redondea a 2 decimales, por lo que la suma repartida puede diferir del total pagado por centavos.
- El inventario inicial "una vez por variante" solo se valida en código, sin restricción única en la base de datos.
- Anular un pago no registra quién lo anuló ni cuándo.

### Código

- La conversión del texto del método de pago a `MetodoPago` está duplicada en `VentasController` y `PagosVentaController`.
- `InventarioController.Ajustar` no captura el error de serialización (40001) y respondería 500 en lugar de 409.
- `EsConflictoDeConcurrencia` está duplicada en `VentasController` y `PagosVentaController`.
- `AppDbContext.cs` supera las 380 líneas: evaluar dividirlo en una configuración por entidad (`IEntityTypeConfiguration&lt;T&gt;`), sin cambiar el modelo ni crear migración.
- Advertencias NU1902/NU1903 por una dependencia de las herramientas de EF.
- `dotnet-ef` en 10.0.0 y el runtime en 10.0.16 (actualizar la herramienta).

### Otros

- SonarCloud: confirmar que la alerta de "request forgery" en `App.tsx` quedó marcada como falso positivo y que el Quality Gate pasa.

## Próxima meta: beta

Una beta para que los dueños de Bulk y Bulk Women empiecen a usar la app con datos reales. Requisito principal: un esquema de base de datos estable, que después solo crezca (tablas o columnas opcionales nuevas) sin renombrar ni cambiar tipos con datos reales dentro.

Antes de la beta, en este orden:

1. Historial por cliente (hecho).
2. Modelo de caja, gastos y retiros, con saldo inicial de caja. Los pagos de ventas deben conectarse a la caja, y el efecto en dinero de compras `NoRecibida` y `Cancelada` llega aquí.
3. Pagos a proveedores (deuda por compra).
4. Anular una venta (movimientos `AnulacionVenta`).
5. Registrar quién anuló un pago y cuándo.
6. Vistas mínimas del frontend para el uso diario: productos, proveedores, compras, inventario, clientes y ventas con abonos.
7. Seguridad: exigir el rol en los endpoints, crear las cuentas de los dueños en producción, cookie con `SecurePolicy` explícita, revisar `AllowedHosts` y proteger o eliminar `GET /api/negocios`.
8. Despliegue en VPS y backups.

Después de la beta: dashboard y reportes (módulo financiero).

## Siguiente paso

Diseñar el modelo de caja, gastos y retiros, con saldo inicial de caja: la pieza más grande del esquema que falta antes de la beta.

## Reglas de negocio por implementar

- Los dueños son administradores: pueden aplicar descuentos libremente y corregir el stock mediante ajustes. Falta que el servidor aplique el rol.
- Por definir con los dueños: si suelen rebajar prendas sueltas o casi siempre dan un descuento sobre el total. El backend conserva ambos tipos; la decisión es cuál muestra primero el frontend al registrar una venta.
- Saldo inicial de caja como movimiento propio.
- Pedido no recibido (robo o extravío): el dinero se da por perdido. Pedido cancelado: el dinero se devuelve.
- Ventas:
  - Anulación de ventas.
- Módulo financiero: rendimiento por día, mes y año, por prenda y por categoría, con gráficos.