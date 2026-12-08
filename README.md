# Bulk Manager

Aplicación web privada de gestión comercial (inventario, ventas, compras, caja)
para los emprendimientos Bulk y Bulk Women.

## Stack
- Backend: ASP.NET Core Web API (.NET 10) + EF Core
- Base de datos: PostgreSQL
- Frontend: React + TypeScript + Vite (pendiente)

## Estructura
- `backend/`: API
- `frontend/`: interfaz web
- `docs/`: documentación

## Desarrollo local
1. Copia `.env.example` a `.env` y cambia la clave
2. `docker compose up -d`
3. `dotnet run --project backend/Bulkmanager.Api`