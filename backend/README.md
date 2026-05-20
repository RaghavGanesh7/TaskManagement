# Task Management

Full-stack task management system: .NET 8 Web API backend and React frontend (in progress).

## Repository layout

| Path | Description |
|------|-------------|
| [`backend/`](backend/) | .NET solution (`TaskManagement.sln`) — API, application, domain, infrastructure, tests |
| `frontend/` | React SPA *(coming soon)* |

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- SQL Server — [Docker](#sql-server-docker) on `localhost:1433` or LocalDB
- [EF Core CLI](https://learn.microsoft.com/en-us/ef/core/cli/dotnet): `dotnet tool install --global dotnet-ef`

## Quick start (API)

### 1. SQL Server (Docker)

```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=YourStrong@Passw0rd" \
  -p 1433:1433 --name taskmanagement-sql \
  -d mcr.microsoft.com/mssql/server:2022-latest
```

Use the same password in your connection string below.

### 2. Local configuration

`appsettings.Development.json` is not committed (secrets). Copy the template:

```bash
cp backend/TaskManagement.Api/appsettings.Development.example.json \
   backend/TaskManagement.Api/appsettings.Development.json
```

Edit `DefaultConnection` in `appsettings.Development.json` — set `User Id`, `Password`, and server if needed.

### 3. Database migrations

From `backend/`:

```bash
dotnet ef database update --project TaskManagement.Infrastructure --startup-project TaskManagement.Api
```

This creates `TaskManagementDb` and applies the initial migration (includes 10 seed tasks).

### 4. Run the API

From `backend/`:

```bash
dotnet run --project TaskManagement.Api
```

| Resource | URL |
|----------|-----|
| API (HTTP) | http://localhost:5296 |
| Swagger UI | http://localhost:5296/swagger |
| HTTPS profile | https://localhost:7271 (when using the `https` launch profile) |

### 5. Run tests

From `backend/`:

```bash
dotnet test TaskManagement.sln --nologo
```

## API endpoints

| Method | Path | Description |
|--------|------|-------------|
| `GET` | `/api/tasks` | List tasks (optional `?status=` & `?priority=`) |
| `GET` | `/api/tasks/{id}` | Get task by ID |
| `POST` | `/api/tasks` | Create task |
| `PUT` | `/api/tasks/{id}` | Update task |
| `DELETE` | `/api/tasks/{id}` | Soft-delete task |
| `GET` | `/api/tasks/summary` | Task counts by status and priority (raw SQL) |

## Frontend

The React app will live under `frontend/` and call the API at `http://localhost:5296` during local development. Setup instructions will be added when the UI is in place.

## Further documentation

- [`CLAUDE.md`](CLAUDE.md) — architecture notes and commands for AI-assisted development
