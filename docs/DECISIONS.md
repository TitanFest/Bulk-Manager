# Decisiones técnicas

Cada decisión indica qué se decidió y por qué. Fecha de la última revisión: 2026-12-10.

## Arquitectura
- **Monolito modular**, sin microservicios: son dos negocios pequeños; la complejidad extra no se justifica.
- **Backend:** ASP.NET Core Web API (.NET 10), EF Core 10, Npgsql. Conocimiento previo de C#.
- **Base de datos:** PostgreSQL 17 en Docker Compose. Dinero con `decimal(18,2)`, restricciones estrictas.
- **Frontend:** React + TypeScript + Vite (SPA). No se usa Next.js: es una app privada, sin SEO.
- **Dev:** el proxy de Vite reenvía `/api` a la API (http://localhost:5272), sin configurar CORS.

## Multiempresa
- Una sola base de datos con `NegocioId` en cada tabla de negocio.
- Claves foráneas compuestas `(NegocioId, Id)` entre tablas relacionadas: la base de datos impide mezclar negocios.
- El negocio activo se valida en el servidor con la política `AccesoNegocio` (hoy sale de la URL; el usuario solo entra a los negocios que tiene en `UsuarioNegocio`).
- El rol va en `UsuarioNegocio` (alguien puede ser propietario de un negocio y empleado de otro).

## Seguridad
- ASP.NET Core Identity con cookie `HttpOnly`; sin sesión la API responde 401/403, no redirige.
- Bloqueo tras 5 intentos fallidos (15 minutos).
- Secretos (cadena de conexión, usuario de desarrollo) en `user-secrets`; `.env` fuera del repo.

## Catálogo
- `Producto` y `VarianteProducto` (talla y color en la variante). Sin proveedor en el producto.

## Decisiones tomadas, aún sin implementar
- **Inventario como historial de movimientos** (no un número de stock editable).
- **Lotes por compra:** cada compra crea lotes con proveedor, costo y cantidad. Al vender, FIFO por defecto con elección manual opcional. Motivo: saber de qué proveedor viene cada prenda y comparar costos y calidad.
- **Pagos** como entidad propia (no guardar saldo pendiente como dato editable).
- **Costo guardado en cada línea de venta**, para calcular la ganancia real.

## Proceso
- Commits convencionales (`feat`, `fix`, `chore`, `docs`, `refactor`, `test`).
- Un solo repo (monorepo): `backend/`, `frontend/`, `docs/`.