# SuperMarket

Sistema de supermercado hecho con **ASP.NET Core MVC (.NET 10)**, **Entity Framework Core** y **SQL Server**.
Proyecto final de UNICDA — Madison Ramirez.

## Qué hace

| Rol | Acceso |
|---|---|
| **Admin** | Inventario, Nuevo artículo (con precio), Reportes (filtros + exportar a PDF) y Usuarios (crear cajeros) |
| **Cajero** | Solo **Ventas**: catálogo por categoría, carrito, pago en Efectivo o Tarjeta y factura en PDF |

Cualquier ruta que no corresponda al rol redirige a "Acceso denegado".

### Reglas de negocio
- ITBIS: 18 % del subtotal.
- Tarjeta: comisión de 3 % sobre (subtotal + ITBIS). Efectivo no paga comisión.
- Efectivo: el monto recibido debe ser mayor o igual al total; se muestra la devuelta.
- El servidor recalcula todo con los precios de la base de datos (no confía en el navegador).
- Cada venta descuenta el stock; no se puede vender más de lo disponible.
- Stock bajo: menos de 8 unidades.
- La factura y el reporte se exportan con **Guardar como PDF** desde el diálogo de impresión del navegador.

## Requisitos
- .NET 10 SDK
- SQL Server Express con instancia `SQLEXPRESS` (u otra, ver paso 2)
- Visual Studio 2022+ o la CLI de `dotnet`
- SSMS (opcional, para consultar la base)

## Puesta en marcha

### 1. Clonar
```bash
git clone <url-del-repositorio>
cd SuperMarket
```

### 2. Cadena de conexión
Está en `appsettings.json`:
```json
"ConnectionStrings": { "Default": "Server=localhost\\SQLEXPRESS; Database=SuperMarketDb; Trusted_Connection=True; TrustServerCertificate=True" }
```
Cambia `localhost\\SQLEXPRESS` si tu instancia se llama distinto.

### 3. Clave del administrador inicial (user-secrets)
La clave del primer Admin **no está en el código**. Guárdala en los secretos de usuario, dentro de la carpeta del proyecto:
```bash
dotnet user-secrets set "Clave" "<elige-una-clave>"
```
En Visual Studio: clic derecho al proyecto, **Manage User Secrets**, y escribe `{ "Clave": "<elige-una-clave>" }`.

### 4. Crear la base de datos
Con las migraciones incluidas en el repositorio:
```bash
dotnet ef database update
```
o, en Visual Studio, en la Package Manager Console: `Update-Database`.

### 5. Ejecutar
```bash
dotnet run
```
o F5 en Visual Studio. Abre la dirección que muestre la consola.

## Usuarios
- **Admin:** al arrancar por primera vez, si la tabla de usuarios está vacía, se crea el usuario `Madison` con rol `Admin` y la clave configurada en el paso 3.
- **Cajeros:** inicia sesión como Admin, entra a **Usuarios**, **Crear**. Todo usuario creado desde ahí es `Cajero`.

## Estructura
```
Controllers/   Lógica del servidor (Cuenta, Articulos, Ventas, Reportes, Usuario, Home)
Models/        Entidades y DTOs (Articulo, Categoria, Usuarios, Venta, DetalleVenta, ...)
Data/          DbContext de Entity Framework
Migrations/    Historial de la base de datos
Views/         Vistas Razor
wwwroot/       CSS y JavaScript
```

## Consultas útiles en SSMS
```sql
-- Total vendido por método de pago
SELECT MetodoDePago, COUNT(*) AS Ventas, SUM(Total) AS TotalVendido
FROM Ventas
GROUP BY MetodoDePago;
```
