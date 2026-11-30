# PRONAT — Enterprise Backend API (.NET 6)

[![CI](https://github.com/JonPerAlv/PORTAFOLIO_PRONAT_BACK/actions/workflows/ci.yml/badge.svg)](https://github.com/JonPerAlv/PORTAFOLIO_PRONAT_BACK/actions/workflows/ci.yml)
![.NET 6](https://img.shields.io/badge/.NET-6.0-512BD4?logo=dotnet&logoColor=white)
![EF Core + Dapper](https://img.shields.io/badge/Data-EF%20Core%20%2B%20Dapper-CC2927)
![SQL Server GIS](https://img.shields.io/badge/SQL%20Server-Spatial%20GIS-CC2927?logo=microsoftsqlserver&logoColor=white)
![License](https://img.shields.io/badge/Edition-Sanitized%20Portfolio-2ea44f)

Enterprise REST API built with **ASP.NET Core 6** using an N-Layer architecture to power a nationwide agri-food technical assistance platform — managing agricultural programs, producers, field technicians, land plots, diagnostics, evaluation instruments, executive dashboards, and geospatial analytics.

> **Portfolio Note:** This repository is a **sanitized public snapshot** of a production enterprise backend. Commit history is intentionally squashed, and all connection strings, JWT keys, and production domains were replaced with example templates (`PRONAT.API/appsettings.example.json`) or environment variables.

---

## Architecture Overview

```mermaid
flowchart LR
    Client["Angular 19 SPA<br/>(PORTAFOLIO_PRONAT_FRONT)"] -->|HTTPS + JWT| API["PRONAT.API<br/>Controllers, CORS, Swagger,<br/>Token Renewal Middleware"]
    API --> BLL["PRONAT.BLL<br/>Business Services"]
    API -.-> IOC["PRONAT.IOC<br/>Dependency Injection"]
    BLL --> DAL["PRONAT.DAL<br/>EF Core 7 + Dapper"]
    DAL --> DB[("Microsoft SQL Server<br/>+ Spatial Types")]
    BLL --> DTO["PRONAT.DTO<br/>AutoMapper Contracts"]
    DAL --> Model["PRONAT.Model<br/>Domain Entities"]
    API --> Util["PRONAT.Utility<br/>JWT, Crypto, Helpers"]
```

### Solution Structure (`PRONAT.sln`)

```text
PRONAT.sln
├── PRONAT.API       # REST controllers, custom middlewares, CORS, Swagger, JWT config
├── PRONAT.BLL       # Business logic and application services
├── PRONAT.DAL       # Repositories (EF Core + Dapper) and DbContext
├── PRONAT.DTO       # Data Transfer Objects
├── PRONAT.IOC       # Dependency Injection container registrations
├── PRONAT.Model     # Domain entities / database models
└── PRONAT.Utility   # Shared utilities (JWT, encryption, connection helpers, AutoMapper)
```

---

## Tech Stack & Key Capabilities

- **Runtime & Framework:** .NET 6 / ASP.NET Core Web API
- **Hybrid Data Access:** Entity Framework Core 7 + **Dapper** for high-performance reporting queries and SQL Server Stored Procedures
- **Geospatial Support:** Microsoft SQL Server Spatial Types (`Microsoft.SqlServer.Types`)
- **Security:** JWT Bearer authentication + custom sliding token renewal middleware (`UseTokenRenewal`)
- **Object Mapping & Docs:** AutoMapper 12 + Swagger / OpenAPI (Swashbuckle)

### Main API Modules
- `UsuarioController` & `ADMINController` — JWT authentication, users, roles, and administration
- `DASHController` — Aggregations and KPIs for executive dashboards
- `ProductoresController`, `TecnicosController`, `PrediosController`, `ECASController` — Territorial & field operations management
- `DiagnosticoController` & `InstrumentosController` — Field diagnostics and evaluation instruments
- `ProgramasController`, `CatalogosController`, `UnidadesController` — Catalogs and agricultural programs
- `ReportesController` & `ArchivosController` — Report generation and document management

---

## Related Repositories

- **Frontend (Angular 19 + GIS & Analytics):** [PORTAFOLIO_PRONAT_FRONT](https://github.com/JonPerAlv/PORTAFOLIO_PRONAT_FRONT)
- **GitHub Profile & Full Portfolio:** [JonPerAlv](https://github.com/JonPerAlv)

---

## Local Setup

### Prerequisites
- [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0)
- Microsoft SQL Server (local or remote)

### Steps
1. Configure `PRONAT.API/appsettings.json` based on `PRONAT.API/appsettings.example.json`:
   - Set `ConnectionStrings:cadenaSQL` (or environment variable `PRONAT_CONNECTION_STRING`)
   - Set `Jwt:Key`, `Jwt:Issuer`, `Jwt:Audience`, and `AllowedOrigins`
2. Restore and run:
   ```bash
   dotnet restore PRONAT.sln
   dotnet run --project PRONAT.API/PRONAT.API.csproj
   ```
3. Open Swagger UI at `https://localhost:<port>/swagger`.

---

## Author

**Jonathan Peralta** — Senior Full-Stack .NET & Angular Engineer | Technical Project Lead  
[LinkedIn](https://www.linkedin.com/in/jonperalv) · [GitHub](https://github.com/JonPerAlv)
