# 🏥 AddisMedConnect API — Emergency Medical Operations Engine

[![.NET 10](https://img.shields.io/badge/.NET_10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-316192?style=for-the-badge&logo=postgresql&logoColor=white)](https://www.postgresql.org/)
[![EF Core](https://img.shields.io/badge/EF_Core-10.0-512BD4?style=for-the-badge&logo=nuget&logoColor=white)](https://learn.microsoft.com/ef/core/)
[![SignalR](https://img.shields.io/badge/SignalR-WebSockets-007c75?style=for-the-badge&logo=socketdotio&logoColor=white)](https://dotnet.microsoft.com/apps/aspnet/signalr)
[![Docker](https://img.shields.io/badge/Docker-2496ED?style=for-the-badge&logo=docker&logoColor=white)](https://www.docker.com/)
[![Scalar](https://img.shields.io/badge/API_Docs-Scalar-black?style=for-the-badge)](https://scalar.com/)

> **AddisMedConnect API** is the backend engine powering the Addis Ababa Metropolitan Emergency Healthcare Network. It provides high-throughput REST endpoints, bi-directional SignalR WebSocket streaming, and automated bed reservation logic to connect the national **907 Dispatch** with metropolitan trauma centers.

---

## 🏛️ Clean Architecture Design

The backend strictly adheres to Clean Architecture principles, ensuring complete decoupling of business logic from infrastructure and UI concerns:

```
AddisMedConnect/
├── AddisMedConnect.Api/             # Controllers, SignalR Hubs (BedHub, EmergencyHub), Rate Limiting, OpenAPI
├── AddisMedConnect.Application/     # Service Interfaces, Business Orchestration, DTOs, Validations
├── AddisMedConnect.Domain/          # Core Domain Entities (Hospital, Bed, Incident, Ambulance, User), Enums
└── AddisMedConnect.Infrastructure/  # EF Core DbContext, Npgsql PostgreSQL Provider, Migrations, HybridCache
```

---

## ⚡ Core Technical Features

### 1. Real-Time SignalR WebSockets
- `/hubs/beds`: Broadcasts real-time bed transitions (`Available` $\leftrightarrow$ `Reserved` $\leftrightarrow$ `Occupied` $\leftrightarrow$ `Cleaning`) to all connected hospital nurse consoles and dispatchers with zero delay.
- `/hubs/emergency`: Pushes instant dispatch notifications, incident triage updates, and ambulance telemetry pings.

### 2. Multi-Stage Hybrid Caching
- Implements `Microsoft.Extensions.Caching.Hybrid` (.NET 2-level caching) with an in-memory L1 cache and serialized L2 cache for instant facility availability queries under emergency surges.

### 3. Enterprise Rate Limiting & Brute-Force Protection
- Configured via `Microsoft.AspNetCore.RateLimiting`:
  - **AuthLimiter**: Fixed-window limiter (10 attempts/minute) on login endpoints to defend against credential stuffing.
  - **ApiLimiter**: Token-bucket limiter (60 token capacity with replenishment) for general traffic protection.
  - **Account Lockout**: Progressive security lockouts with automated retry countdowns (`423 Locked`).

### 4. Interactive API Documentation
- Integrated with **Scalar** OpenAPI documentation. In development, explore and test endpoints at `/scalar/v1`.

---

## 🔑 Pre-Seeded Institutional Demo Accounts

On initial startup, `DbInitializer` automatically runs EF Core migrations and seeds referral hospitals (Tikur Anbessa, St. Paul's, AaBET, Zewditu, Yekatit 12, etc.) and operational accounts:

| Role | Email / ID | Password | Access Scope |
| :--- | :--- | :--- | :--- |
| **907 Dispatcher** | `dispatcher@addismedconnect.et` | `ChangeMe123!` | Incident intake & bed reservations |
| **Triage Nurse** | `triage@addismedconnect.et` | `ChangeMe123!` | Clinical intake & bed assignments |
| **Ambulance Driver** | `driver@addismedconnect.et` | `ChangeMe123!` | Fleet GPS coordinate updates |
| **Discharge Clerk** | `discharge@addismedconnect.et` | `ChangeMe123!` | Bed discharge & sanitization turnover |
| **System Admin** | `admin@addismedconnect.et` | `ChangeMe123!` | Full governance & support ticket queue |

---

## 🛠️ Local Development & Execution

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [PostgreSQL](https://www.postgresql.org/) (Running on `localhost:5432`)

### Configuration
Update `AddisMedConnect.Api/appsettings.json` with your database credentials:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=AddisMedConnectDb;Username=postgres;Password=your_password"
  },
  "Jwt": {
    "Key": "YOUR_STRONG_DEVELOPMENT_SECRET_KEY"
  }
}
```

### Run Migrations & Launch Server
```bash
cd AddisMedConnect.Api
dotnet restore
dotnet run
```
*The database schema will automatically migrate and seed on launch.*

---

## 🐳 Docker Production Build (Render Ready)

A multi-stage `Dockerfile` is included in the root directory for cloud containerization:

```bash
docker build -t addismedconnect-api .
docker run -p 8080:8080 -e ConnectionStrings__DefaultConnection="Host=...;Database=..." addismedconnect-api
```

---

## 📄 Author & Attribution

Developed by **Sultan Husen** · [GitHub](https://github.com/your-username) · [LinkedIn](https://linkedin.com)
