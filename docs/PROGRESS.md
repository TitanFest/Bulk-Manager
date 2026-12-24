# Progreso

Última actualización: 2026-12-24 (revisada contra el código).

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
- Historial por cliente (`GET .../clientes/{id}/historial`): datos del cliente, resumen (número de ventas, total comprado, total pagado y saldo pendiente) y la lista de sus ventas. Cada venta muestra el total a precio de lista, el descuento total (con su desglose entre descuento en prendas y descuento sobre el total), el total cobrado, lo pagado y el saldo, más el detalle por línea con precio de lista, descuento por prenda y precio final. Las ventas anuladas aparecen en la lista pero no cuentan en el resumen, y los pagos anulados no cuentan como pagados. Responde 404 si el cliente no es del negocio.
- Ventas (`GET` y `POST .../ventas`): líneas con precio de lista, descuento por línea y descuento sobre el total (en valor o porcentaje, repartido entre las líneas), cliente opcional y salida de stock FIFO en una transacción serializable. Cada salida guarda el lote de origen y su costo real (con domicilio). Se devuelve la ganancia por línea y por venta; si el costo es desconocido, queda `null`.
- Pagos y abonos de ventas (`GET` y `POST .../ventas/{id}/pagos`, `POST .../pagos/{id}/anular`): el saldo se calcula, no se permite pagar más que el saldo ni pagar una venta anulada, y un pago no se edita ni se borra, se anula.
- Pagos al crear la venta (campo opcional `pagos` en `POST .../ventas`, uno o varios, con la fecha de la venta): se guardan en la misma transacción que la venta y el stock. Las reglas viven en `ReglasDePago` (con pruebas): cada monto mayor que cero, la suma no puede superar el total y el cliente es obligatorio si queda saldo pendiente. La respuesta incluye `Pagado` y `Saldo`. Aún no generan movimientos de caja.
- Cuentas (`GET` y `POST .../cuentas`, `POST .../cuentas/{id}/desactivar` y `.../activar`): cada negocio nace con una cuenta "Efectivo" (la crea la migración); las digitales (Nequi, Bancolombia...) las crean los dueños. El nombre es único por negocio sin importar mayúsculas, y no se puede desactivar la única cuenta de efectivo activa.
- Los pagos de venta llevan cuenta (`CuentaId`), tanto en abonos como al crear la venta. Si no se indica, se deduce cuando solo hay una cuenta posible del tipo que corresponde (efectivo a una de efectivo, transferencia a una digital); si hay varias, se pide elegir. Los pagos `Otro` (sin dinero, por ejemplo un trueque) no llevan cuenta y exigen notas. Reglas en `ResolutorDeCuentas`, con pruebas.
- Caja: tabla `MovimientoCaja`, donde solo se añaden filas: el signo del monto indica si entra o sale dinero y el saldo es la suma. La base de datos exige restricciones por tipo (signo, referencias y motivo), un movimiento como máximo por pago de venta, un saldo inicial por cuenta y que cuenta y pago sean del mismo negocio. `Negocio.FechaAperturaCaja` guarda cuándo se abrió la caja.
- Apertura de caja (`POST .../caja/apertura`, una sola vez por negocio, se puede abrir en cero y no se edita: las diferencias se corrigen con ajustes) y saldos por cuenta (`GET .../caja/saldos`). Reglas en `ReglasDeApertura` y `FechaColombia` (fecha con la hora de Colombia, UTC−5), con pruebas.
- Aportes, retiros y ajustes de caja (`POST .../caja/movimientos`) y listado (`GET .../caja/movimientos`). Reglas en `ReglasDeMovimientoManual`, con pruebas: la caja debe estar abierta, la fecha no puede ser futura ni anterior a la apertura, un ajuste exige motivo y una cuenta no puede quedar en negativo.
- Proyecto de pruebas `BulkManager.Tests` (xUnit) con 67 pruebas: `AsignadorDeLotes`, `CalculadorDeDescuentos`, `ReglasDePago`, `ResolutorDeCuentas`, `ReglasDeApertura`, `FechaColombia` y `ReglasDeMovimientoManual`.
- `CalculadorDeDescuentos` (`Services/`): precio con descuento de línea, descuento sobre el total y repartición entre líneas. La repartición redondea hacia abajo y da los pesos sueltos a las líneas con mayor decimal, así la suma es exacta y ninguna línea queda con descuento negativo.
- Frontend: login, selector de negocio y lista de categorías, con manejo de errores de red. Es lo único que existe del frontend.
- Restos de la plantilla eliminados.

## Pendiente

- Los pagos de venta deben crear movimientos de caja (reglas en "Reglas de negocio por implementar").
- Caja: gastos con categorías, transferencias entre cuentas, arqueo y anulación de movimientos manuales.
- Editar y desactivar categorías, productos, variantes, proveedores y clientes. Hoy la API solo tiene `GET` y `POST`.
- Castigar el saldo de una venta que no se pudo cobrar.
- Anular una venta (devuelve el stock con movimientos `AnulacionVenta`).
- Devoluciones y cambios de prenda (por definir con los dueños; tocan venta, inventario y caja).
- Compras: marcar `NoRecibida` y `Cancelada` (el efecto en dinero llega con caja) y anulación.
- Pagos a proveedores (deuda por compra).
- Mostrar el inventario inicial y los ajustes en el desglose por lote de `GET .../inventario`.
- Más pruebas automáticas: `CargarLotesAsync`, aislamiento entre negocios, stock y pagos.
- Pantallas del frontend: productos, proveedores, compras, inventario, clientes, ventas y caja.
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
- Un doble envío (doble clic) registra dos veces el mismo movimiento de caja: el frontend debe bloquear el botón mientras la petición está en curso.
- Los aportes, retiros y ajustes de caja aún no se pueden anular.

### Código

- La conversión del texto del método de pago a `MetodoPago` está duplicada en `VentasController` y `PagosVentaController`.
- `InventarioController.Ajustar` no captura el error de serialización (40001) y respondería 500 en lugar de 409.
- `EsConflictoDeConcurrencia` está duplicada en `VentasController`, `PagosVentaController` y `CajaController`.
- `AppDbContext.cs` supera las 500 líneas: evaluar dividirlo en una configuración por entidad (`IEntityTypeConfiguration<T>`), sin cambiar el modelo ni crear migración.
- Advertencias NU1902/NU1903 por una dependencia de las herramientas de EF.
- `dotnet-ef` en 10.0.0 y el runtime en 10.0.16 (actualizar la herramienta).

### Otros

- SonarCloud: confirmar que la alerta de "request forgery" en `App.tsx` quedó marcada como falso positivo y que el Quality Gate pasa.

## Próxima meta: beta

Fecha límite: 31 de enero de 2027 (el 1 de febrero vuelve a la universidad). Fecha fija y alcance flexible: si hay atraso, se recorta desde el final de la lista.

Requisito principal: un esquema de base de datos estable en la beta real, que después solo crezca (tablas o columnas opcionales nuevas) sin renombrar ni cambiar tipos con datos reales dentro.

### Hito 1: versión de prueba (hacia el 10 de enero)

Desplegada y accesible para los dueños, con datos de prueba (la base se puede reiniciar). Sirve para recoger sus respuestas con la app delante.

- Pantallas: base de la aplicación, productos con variantes, inventario inicial y stock, clientes con historial, ventas con pagos, descuentos y fecha.
- Despliegue: dominio, servidor y HTTPS.

### Hito 2: beta real (hasta el 31 de enero)

Con datos reales de los dueños.

1. Pagos de venta que crean movimientos de caja.
2. Anular una venta.
3. Editar y desactivar datos básicos.
4. Pantallas de caja (apertura, saldos, aportes, retiros y ajustes), compras y edición.
5. Crear las cuentas de los dueños en producción y revisar la seguridad (cookie, `AllowedHosts`, `GET /api/negocios`).
6. Copias de seguridad, reinicio de la base y carga de los datos reales.

### Después de la beta (versión 2)

Gastos con categorías, pagos a proveedores, transferencias entre cuentas, arqueo, castigo de saldos, devoluciones y cambios, registrar quién anuló un pago, reportes, lista de deudores con antigüedad, alertas de stock bajo y exportar a Excel. Son tablas nuevas, así que se agregan sin romper lo existente.

## Siguiente paso

Base del frontend (navegación y cliente de la API) y la pantalla de productos con variantes.

## Reglas de negocio por implementar

- Los dueños son administradores: pueden aplicar descuentos libremente y corregir el stock mediante ajustes. Falta que el servidor aplique el rol.
- Por definir con los dueños: si suelen rebajar prendas sueltas o casi siempre dan un descuento sobre el total. El backend conserva ambos tipos; la decisión es cuál muestra primero el frontend al registrar una venta.
- Por definir con los dueños: qué cuentas usan (efectivo, Nequi, Bancolombia, Daviplata, Banco de Bogotá y tarjetas), cómo manejan las devoluciones y los cambios de prenda, y si quieren hacer arqueo de caja y con qué frecuencia. Las devoluciones tocan venta, inventario y caja, así que conviene decidirlas antes de la beta.
- Caja (diseño propuesto, la regla 1 pendiente de aprobar):
  1. Un pago que entra dinero (Efectivo o Transferencia) exige la caja abierta, aunque sea en cero.
  2. Si la fecha del pago es anterior a la apertura, se guarda en la venta pero no crea movimiento, porque ese dinero ya estaba en el saldo inicial.
  3. En cualquier otro caso crea un movimiento `CobroVenta` en la misma transacción.
  4. Un pago `Otro` nunca crea movimiento.
  5. Al anular un pago con movimiento, se crea una anulación con el signo contrario; si no tenía movimiento, no se crea nada.
- Caja: la apertura es obligatoria pero puede hacerse en cero, para quien empiece solo con su inventario. Un pedido pagado con dinero personal de un dueño se registrará como un aporte más un pago a proveedor.
- Gastos del negocio (publicidad, pago a modelos, arriendo...) llevan categoría y no son retiros. Los retiros son lo que los dueños se llevan para ellos y no cuentan como gasto.
- Castigar el saldo de una venta: cuando un cliente no paga, los dueños pueden cerrarla dando por perdido lo que falta. El saldo castigado se guarda aparte (con motivo, fecha y quién lo hizo), no mueve la caja porque no entra dinero y se resta de la ganancia real. Si el cliente paga después, el pago se registra igual (por definir cómo se ajusta el castigo).
- Editar y desactivar: lo que tiene historial no se borra, se desactiva (ya tienen el campo `Activo`). Corregir nombres, descripciones o teléfonos es libre, y cambiar el precio de lista solo afecta ventas futuras. Lo que afecta dinero pasado (costos, cantidades, montos) no se edita: se corrige con anulaciones o ajustes. El borrado real solo sería posible si el registro nunca se usó.
- Pedido no recibido (robo o extravío): el dinero se da por perdido. Pedido cancelado: el dinero se devuelve.
- Ventas:
  - Anulación de ventas.
  - La fecha de la venta se propone con la de hoy y se puede cambiar, para registrar ventas antiguas (por ejemplo, las que clientes de confianza todavía deben). No puede ser futura; esa regla falta en `POST .../ventas`.
- Módulo financiero: rendimiento por día, mes y año, por prenda y por categoría, con gráficos. Las estadísticas se calculan sobre las ventas y no sobre la caja.