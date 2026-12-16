# Decisiones técnicas

Cada decisión indica qué se decidió y por qué. Última revisión: 2026-12-13.

## Arquitectura
- **Monolito modular**, sin microservicios: son dos negocios pequeños; la complejidad extra no se justifica.
- **Backend:** ASP.NET Core Web API (.NET 10), EF Core 10, Npgsql. Conocimiento previo de C#.
- **Base de datos:** PostgreSQL 17 en Docker Compose. Dinero con `decimal(18,2)`, restricciones estrictas (`CHECK`) para proteger cantidades y costos.
- **Frontend:** React + TypeScript + Vite (SPA). No se usa Next.js: es una app privada, sin SEO.
- **Dev:** el proxy de Vite reenvía `/api` a la API (http://localhost:5272), sin configurar CORS.

## Multiempresa
- Una sola base de datos con `NegocioId` en cada tabla de negocio.
- Claves foráneas compuestas `(NegocioId, Id)` entre tablas relacionadas: la base de datos impide mezclar negocios.
- El negocio activo se valida en el servidor con la política `AccesoNegocio` (hoy sale de la URL; el usuario solo entra a los negocios que tiene en `UsuarioNegocio`). El frontend nunca decide el acceso.
- El rol va en `UsuarioNegocio` (alguien puede ser propietario de un negocio y empleado de otro).

## Seguridad
- ASP.NET Core Identity con cookie `HttpOnly`; sin sesión la API responde 401/403, no redirige.
- Bloqueo tras 5 intentos fallidos (15 minutos).
- Secretos (cadena de conexión, usuario de desarrollo) en `user-secrets`; `.env` fuera del repo.
- SonarCloud analiza el repositorio. Alerta de "request forgery" en el `fetch` de categorías: se considera falso positivo (URL relativa con prefijo fijo, id entero validado, autorización en el servidor).

## Catálogo
- `Producto` y `VarianteProducto` (talla y color en la variante). Sin proveedor en el producto.

## Compras y proveedores
- Los proveedores son por negocio.
- Una compra no se edita ni se borra: tiene estados. `Pedida` (no suma stock), `Recibida` (suma stock y crea el lote), `NoRecibida` (se perdió, el dinero se da por perdido), `Cancelada` (el dinero se devuelve) y `Anulada` (error de digitación).
- Recibir una compra ocurre en una sola transacción, con actualización condicional del estado para que no se pueda recibir dos veces.
- El domicilio (`CostoEnvio`) se reparte en partes iguales entre todas las prendas del pedido; el costo real de cada prenda es su costo del proveedor más esa parte. Se puede indicar al crear la compra o al recibirla. El reparto proporcional al valor queda como mejora futura.

## Inventario y lotes
- El stock no es un número editable: es la suma de `MovimientoInventario` (solo se añaden).
- **El lote es la línea de compra (`DetalleCompra`):** cada entrada apunta a su línea, y de ahí salen proveedor y costo. Así se puede saber de qué proveedor viene cada prenda y comparar costos en el módulo financiero.
- Tipos de movimiento: `InventarioInicial`, `EntradaCompra`, `SalidaVenta`, `Ajuste`, `AnulacionCompra`.
- Los dueños corrigen el stock con ajustes (motivo obligatorio y confirmación extra), no editando el número.
- Inventario inicial: costo y proveedor opcionales. Si no se saben se guardan como nulos, nunca como cero.
- Venta: descuento por defecto FIFO (lote más antiguo), con elección manual opcional. Aún sin implementar.

## Decisiones tomadas, aún sin implementar
- **Pagos** como entidad propia (no guardar saldo pendiente como dato editable).
- **Costo guardado en cada línea de venta**, para calcular la ganancia real.
- Saldo inicial de caja como movimiento propio.

## Proceso
- Commits convencionales (`feat`, `fix`, `chore`, `docs`, `refactor`, `test`).
- Un solo repo (monorepo): `backend/`, `frontend/`, `docs/`.
- El repositorio de GitHub es la fuente de verdad del proyecto.

## Ventas
- Los pagos son registros propios (`PagoVenta`); el saldo se calcula y nunca se guarda. Un pago no se edita ni se borra: se anula, y un pago anulado no cuenta. Los abonos se registran en transacción serializable para que dos simultáneos no excedan el saldo.
- Descuento por línea (valor por prenda o porcentaje) y descuento sobre el total; el del total se reparte entre las líneas en proporción a su valor, y la última absorbe el redondeo.
- Cada línea guarda como foto el precio de lista, el descuento y el precio final cobrado; la ganancia se calcula sobre lo cobrado.
- Una línea puede salir de varios lotes: cada salida es un movimiento con su lote de origen y su costo real. El costo de la línea es la suma de sus salidas.
- Orden de salida FIFO: primero el inventario inicial, luego los lotes de compra por fecha. El vendedor no elige lote.
- Costo desconocido (inventario inicial sin costo): la ganancia queda sin calcular, nunca se asume que todo es ganancia.