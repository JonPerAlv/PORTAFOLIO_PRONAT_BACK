# PRONAT — Backend API (.NET 6)

API REST empresarial desarrollada en **ASP.NET Core 6** con arquitectura en capas (N-Layer) para la gestión de programas agrícolas, productores, técnicos, predios, diagnósticos, instrumentos de evaluación, catálogos, reportes y tableros ejecutivos.

> **Nota de portafolio:** Esta versión pública ha sido sanitizada para portafolio. Todas las cadenas de conexión, llaves JWT y dominios fueron reemplazados por valores de ejemplo configurables mediante `appsettings.json` o variables de entorno.

## Stack Tecnológico

- **Runtime & Framework:** .NET 6 / ASP.NET Core Web API
- **Acceso a Datos:** Entity Framework Core 7 + Dapper (consultas de alto rendimiento y Stored Procedures en SQL Server)
- **Mapeo:** AutoMapper 12
- **Seguridad:** JWT Bearer Authentication + Middleware personalizado de renovación automática de tokens (`UseTokenRenewal`)
- **Documentación:** Swagger / OpenAPI (Swashbuckle)
- **Base de Datos:** Microsoft SQL Server (incluyendo soporte geoespacial con `Microsoft.SqlServer.Types`)

## Arquitectura en Capas

```text
PRONAT.sln
├── PRONAT.API       # Controladores REST, middlewares, CORS, Swagger, configuración JWT
├── PRONAT.BLL       # Lógica de negocio y servicios de aplicación
├── PRONAT.DAL       # Repositorios (EF Core + Dapper) y DbContext
├── PRONAT.DTO       # Data Transfer Objects
├── PRONAT.IOC       # Inyección de dependencias (Dependency Injection container)
├── PRONAT.Model     # Entidades de dominio / modelo de base de datos
└── PRONAT.Utility   # Utilidades compartidas (JWT, cifrado, conexiones, AutoMapper)
```

## Módulos / Controladores Principales

- `UsuarioController` & `ADMINController` — Autenticación JWT, usuarios, roles y administración
- `DASHController` — Indicadores y agregaciones para dashboards ejecutivos
- `ProductoresController`, `TecnicosController`, `PrediosController`, `ECASController` — Gestión operativa y territorial
- `DiagnosticoController` & `InstrumentosController` — Levantamiento y evaluación de diagnósticos e instrumentos
- `ProgramasController`, `CatalogosController`, `UnidadesController` — Catálogos y programas
- `ReportesController` & `ArchivosController` — Generación de reportes y gestión de archivos
- `MIGController` & `MigracionesController` — Endpoints de migración y verificación de conectividad

## Configuración y Ejecución Local

### Requisitos previos
- [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0)
- Microsoft SQL Server (local o remoto)

### Pasos
1. Configurar `PRONAT.API/appsettings.json` (puedes usar `PRONAT.API/appsettings.example.json` como referencia):
   - Actualizar `ConnectionStrings:cadenaSQL` con tu instancia de SQL Server (o definir la variable de entorno `PRONAT_CONNECTION_STRING`).
   - Configurar `Jwt:Key`, `Jwt:Issuer`, `Jwt:Audience` y `AllowedOrigins`.
2. Restaurar dependencias y ejecutar la API:
   ```bash
   dotnet restore PRONAT.sln
   dotnet run --project PRONAT.API/PRONAT.API.csproj
   ```
3. Abrir la documentación interactiva de Swagger en:
   `https://localhost:<puerto>/swagger`

## Autor

**Jonathan Peralta** — Full-Stack Developer
