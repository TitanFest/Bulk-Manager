# Bulk Manager

Aplicación de escritorio para gestión de inventario, ventas, compras, clientes, proveedores, gastos, caja y reportes.

## Tecnología
- C# / .NET 8
- Windows Forms
- Entity Framework Core 8
- SQLite

## Estructura
- `BulkManager.Domain`: entidades y enums del dominio.
- `BulkManager.Application`: DTOs y contrato de servicios.
- `BulkManager.Infrastructure`: EF Core, SQLite y lógica de persistencia/servicio.
- `BulkManager.App`: interfaz Windows Forms.

## Abrir y ejecutar
1. Instala **Visual Studio 2022** con la carga de trabajo **Desarrollo de escritorio con .NET**.
2. Asegúrate de tener instalado el **.NET 8 SDK** (no solo el Runtime).
3. Abre `BulkManager.sln`.
4. En Visual Studio: **Build > Restore NuGet Packages**.
5. Luego: **Build > Rebuild Solution**.
6. Selecciona `BulkManager.App` como proyecto de inicio y ejecuta.

### Paquetes NuGet
Solo `BulkManager.Infrastructure` necesita paquetes externos:
- `Microsoft.EntityFrameworkCore` 8.0.20
- `Microsoft.EntityFrameworkCore.Sqlite` 8.0.20

Visual Studio debe restaurarlos automáticamente. También puedes ejecutar desde una terminal ubicada en la carpeta donde está `BulkManager.sln`:

```powershell
dotnet restore
dotnet build
```

No es necesario crear migraciones para esta versión: la aplicación crea la base SQLite y sus tablas al iniciar.

## Base de datos
La base de datos se crea como `bulkmanager.db` dentro de la carpeta de datos locales de la aplicación.


Correcciones v2: referencia explícita a System.Windows.Forms.Application y propiedad Concept en CashMovementDto.
