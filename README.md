# Northwind Web

Aplicación ASP.NET Core MVC (.NET 10) con Entity Framework Core y PostgreSQL, desarrollada en la asignatura Desarrollo Web para Integración de Tecnologías (ESPE Santo Domingo).

## Funcionalidades
- Módulos CRUD de Northwind (productos, categorías, clientes, pedidos, empleados, proveedores).
- ASP.NET Core Identity con roles Administrador, Vendedor, Cliente y Consulta.
- Autenticación multifactor (TOTP) con código QR y códigos de recuperación.
- Inicio de sesión federado con Google (OAuth 2.0).
- Alerta automática por SMTP cuando un producto queda por debajo del límite de existencias, con plantilla HTML (`Templates/AlertaStock.html`).

## Configuración
Las credenciales no están en el repositorio. Configurarlas con User Secrets en la carpeta `NorthwindWeb`:

```
dotnet user-secrets set "ConnectionStrings:NorthwindConnection" "Host=localhost;Port=5432;Database=northwind;Username=...;Password=..."
dotnet user-secrets set "ConnectionStrings:NorthwindIdentity" "..."
dotnet user-secrets set "Authentication:Google:ClientId" "..."
dotnet user-secrets set "Authentication:Google:ClientSecret" "..."
dotnet user-secrets set "Email:SmtpHost" "smtp.gmail.com"
dotnet user-secrets set "Email:SmtpPort" "587"
dotnet user-secrets set "Email:Username" "..."
dotnet user-secrets set "Email:Password" "..."
dotnet user-secrets set "Notificaciones:Destinatario" "..."
```

Ejecutar con `dotnet run --launch-profile https` (la URI de Google está registrada para `https://localhost:7207`).

Autor: Sebastián Lanche
