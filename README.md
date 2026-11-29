# AddisMedConnect API

[![Live API](https://img.shields.io/badge/Live_API-onrender.com-007c75?style=flat-square)](https://addismedconnect-server.onrender.com)
[![API Docs](https://img.shields.io/badge/API_Docs-Scalar-black?style=flat-square)](https://addismedconnect-server.onrender.com/scalar/v1)
[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat-square&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-316192?style=flat-square&logo=postgresql&logoColor=white)](https://www.postgresql.org/)
[![EF Core](https://img.shields.io/badge/EF_Core-10.0-512BD4?style=flat-square&logo=nuget&logoColor=white)](https://learn.microsoft.com/ef/core/)
[![SignalR](https://img.shields.io/badge/SignalR-WebSockets-007c75?style=flat-square)](https://dotnet.microsoft.com/apps/aspnet/signalr)
[![Docker](https://img.shields.io/badge/Container-Docker-2496ED?style=flat-square&logo=docker&logoColor=white)](https://www.docker.com/)

The core backend service powering the Addis Ababa Metropolitan Emergency Healthcare Network. AddisMedConnect API provides high-throughput REST APIs, bi-directional SignalR WebSocket event broadcasting, and automated bed allocation algorithms connecting the national **907 Dispatch** with metropolitan trauma centers.

---

## Live Endpoints

- **Production API Root**: [https://addismedconnect-server.onrender.com](https://addismedconnect-server.onrender.com)
- **Interactive Scalar OpenAPI Docs**: [https://addismedconnect-server.onrender.com/scalar/v1](https://addismedconnect-server.onrender.com/scalar/v1)
- **Production Client App**: [https://addismedconnect.netlify.app](https://addismedconnect.netlify.app)

---

## Clean Architecture Structure

The solution strictly follows Clean Architecture principles to isolate domain rules from infrastructure and delivery mechanisms:

```
AddisMedConnect/
├── AddisMedConnect.Api/             # HTTP Controllers, SignalR Hubs, Middleware, Rate Limiting, OpenAPI
├── AddisMedConnect.Application/     # Application Services, Business Logic, DTOs, Interfaces, Validators
├── AddisMedConnect.Domain/          # Core Domain Entities, Value Objects, Domain Enums
└── AddisMedConnect.Infrastructure/  # EF Core DbContext, Npgsql PostgreSQL Provider, Migrations, Seeding
```

### Domain Model & Key Entities
- **EmergencyCase**: Emergency incidents with severity classification (`Red`, `Yellow`, `Green`), caller location, and state lifecycle (`Pending` → `Dispatched` → `InTransit` → `Admitted` → `Discharged`).
- **Hospital & Bed**: Facility coordinates, ward allocations, and four-state bed management (`Available`, `Reserved`, `Occupied`, `Maintenance`).
- **Ambulance & Telemetry**: Fleet unit tracking with live geographic coordinates and status (`Available`, `Dispatched`, `InTransit`, `Returning`).
- **SupportRequest**: Internal ticketing and bug reporting channel for deployed medical and dispatch personnel.
- **User & Security**: Role-based identities (`Admin`, `Dispatcher`, `TriageNurse`, `Driver`) secured with salted BCrypt password hashing.

---

## Core Technical Features

### 1. Real-Time SignalR WebSockets
- `/hubs/beds`: Instant broadcasting of hospital bed state transitions (`Available` $\leftrightarrow$ `Reserved` $\leftrightarrow$ `Occupied` $\leftrightarrow$ `Maintenance`) across all active dispatch and hospital consoles.
- `/hubs/emergency`: Event streams for new 907 emergency calls, triage queue updates, and driver dispatch notices.

### 2. Multi-Stage Hybrid Caching
- Configured via `Microsoft.Extensions.Caching.Hybrid` (.NET 2-tier caching). Provides lightning-fast response times for frequently requested hospital facility and bed inventory queries during peak emergency surges.

### 3. Rate Limiting & Account Security
- Configured with ASP.NET Core RateLimiter middleware:
  - **AuthLimiter**: Fixed-window rate limiter (10 requests per minute) on authentication endpoints to safeguard against credential stuffing.
  - **ApiLimiter**: Token-bucket rate limiter (60 token capacity with replenishment) protecting public REST resources.
  - **Account Lockout**: Progressive account lockout with exponential retry windows (`423 Locked`) upon repeated failed attempts.

### 4. Interactive OpenAPI / Scalar Documentation
- Fully integrated with **Scalar** OpenAPI interface, accessible directly at `/scalar/v1` in both local development and live production environments.

---

## REST Endpoints Overview

| Controller | Route Base | Description |
| :--- | :--- | :--- |
| `AuthController` | `/api/auth` | JWT issuance, credential authentication, account lock verification |
| `EmergencyCasesController` | `/api/emergencycases` | 907 call registration, triage evaluation, case lifecycle updates |
| `HospitalsController` | `/api/hospitals` | Facility metadata, ward capacities, nearest hospital calculations |
| `BedsController` | `/api/beds` | Real-time bed reservation, admission, and maintenance handoff |
| `AmbulancesController` | `/api/ambulances` | Fleet positioning, assignment, and dispatch telemetry |
| `AdminController` | `/api/admin` | System-wide governance for hospitals, beds, ambulances, and users |
| `SupportController` | `/api/support` | Staff issue reporting and operational ticket management |

---

## Local Development Setup

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [PostgreSQL](https://www.postgresql.org/) (Local or Dockerized instance)

### 1. Database Configuration
Update `AddisMedConnect.Api/appsettings.json` or configure environment variables:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=AddisMedConnectDb;Username=postgres;Password=your_password"
  },
  "Jwt": {
    "Key": "YOUR_SECURE_JWT_SECRET_KEY_MINIMUM_32_CHARACTERS"
  }
}
```

### 2. Run Database Migrations & Launch
```bash
cd AddisMedConnect.Api
dotnet restore
dotnet run
```
*The database automatically creates tables and provisions initial Addis Ababa referral facilities (Tikur Anbessa, St. Paul's, Zewditu, etc.) on startup.*

---

## Production Deployment (Docker & Cloud)

A multi-stage `Dockerfile` is provided in the repository root for lightweight, containerized execution:

```bash
docker build -t addismedconnect-api .
docker run -p 8080:8080 -e ConnectionStrings__DefaultConnection="Host=...;Database=..." addismedconnect-api
```

Production builds run as an unprivileged container on Linux with built-in connection string parsing supporting Render PostgreSQL URIs.

---

## Author & Contact

Developed by **Sultan Husen**  
GitHub: [@abuki16](https://github.com/abuki16)
