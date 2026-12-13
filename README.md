# Bulk Manager

Aplicación web privada de gestión comercial (inventario, ventas, compras, caja)
para los emprendimientos Bulk y Bulk Women. Cada negocio mantiene sus propios
datos, aunque ambos usan la misma plataforma.

## Stack
- Backend: ASP.NET Core Web API (.NET 10) + EF Core 10 + Identity
- Base de datos: PostgreSQL 17 (Docker Compose)
- Frontend: React + TypeScript + Vite

## Estructura
- `backend/`: API (`BulkManager.Api`)
- `frontend/`: interfaz web
- `docs/`: documentación (`DECISIONS.md`, `PROGRESS.md`)

## Requisitos
- .NET SDK 10, Node.js 24, Docker Desktop y la herramienta `dotnet-ef`
  (`dotnet tool install --global dotnet-ef --version 10.0.0`)

## Desarrollo local
1. Copia `.env.example` a `.env` y cambia la clave.
2. Levanta la base de datos: `docker compose up -d`.
3. Guarda los secretos de desarrollo (desde `backend/BulkManager.Api`):
   ```powershell
   dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=bulkmanager;Username=bulkmanager;Password=TU_CLAVE"
   dotnet user-secrets set "Seed:Email" "tu_correo@ejemplo.com"
   dotnet user-secrets set "Seed:Password" "TU_CLAVE_DE_USUARIO"
   ```
4. Aplica las migraciones: `dotnet ef database update`.
5. Arranca la API: `dotnet run` (http://localhost:5272).
6. En otra terminal, desde `frontend/`: `npm install` y `npm run dev`
   (http://localhost:5173; el proxy de Vite reenvía `/api` a la API).

Al arrancar en desarrollo, la API crea el usuario de pruebas indicado en `Seed:*`
con acceso a los dos negocios.

## Documentación
- `docs/DECISIONS.md`: decisiones técnicas y su motivo.
- `docs/PROGRESS.md`: qué está hecho, qué falta y cuál es el siguiente paso.