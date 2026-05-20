# Backend

.NET 8 Web API for the Task Management application. The API uses Clean Architecture, EF Core with SQL Server, soft-delete task records, and JWT bearer authentication.

## Repository layout

| Path | Description |
|------|-------------|
| `TaskManagement.Api/` | Controllers, Swagger, CORS, JWT authentication, global error handling |
| `TaskManagement.Application/` | Task and auth services, DTOs, repository interfaces |
| `TaskManagement.Domain/` | Rich domain entities, enums, domain exceptions |
| `TaskManagement.Infrastructure/` | EF Core DbContext, repositories, JWT/password infrastructure, migrations |
| `TaskManagement.Api.Tests/` | API/application service tests |
| `TaskManagement.Domain.Tests/` | Domain tests |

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

Also configure `Jwt` settings:

```json
{
  "Jwt": {
    "Issuer": "TaskManagementApi",
    "Audience": "TaskManagementClient",
    "SecretKey": "dev-secret-key-min-32-chars-long!!"
  }
}
```

Use a strong secret outside local development. Do not commit production secrets.

### 3. Database migrations

From `backend/`:

```bash
dotnet ef database update --project TaskManagement.Infrastructure --startup-project TaskManagement.Api
```

This creates `TaskManagementDb`, applies migrations, creates the `AppUsers` table, and loads the task seed data.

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

Auth endpoints:

| Method | Path | Description |
|--------|------|-------------|
| `POST` | `/api/auth/register` | Create a user and return a JWT |
| `POST` | `/api/auth/login` | Authenticate and return a JWT |
| `GET` | `/api/auth/me` | Return the current authenticated user |

Task endpoints require `Authorization: Bearer <token>`:

| Method | Path | Description |
|--------|------|-------------|
| `GET` | `/api/tasks` | List tasks (optional `?status=` & `?priority=`) |
| `GET` | `/api/tasks/{id}` | Get task by ID |
| `POST` | `/api/tasks` | Create task |
| `PUT` | `/api/tasks/{id}` | Update task |
| `DELETE` | `/api/tasks/{id}` | Soft-delete task |
| `GET` | `/api/tasks/summary` | Task counts by status and priority (raw SQL) |

## Authentication

Register a user:

```bash
curl -i -X POST http://localhost:5296/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@example.com",
    "displayName": "Test User",
    "password": "password123"
  }'
```

Use the returned token:

```bash
curl -i http://localhost:5296/api/auth/me \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

Validation failures use the shared error response shape:

```json
{
  "status": 400,
  "title": "Validation Error",
  "detail": "The Password field must be a string with a minimum length of 8 and a maximum length of 128.",
  "traceId": "..."
}
```

## Further documentation

- [`../README.md`](../README.md) — full project setup
- [`../frontend/README.md`](../frontend/README.md) — frontend setup and API integration
