# Task Management

Full-stack task management application with a .NET Web API backend, SQL Server data store, and React frontend.

## Project structure

| Path | Description |
|------|-------------|
| `backend/` | .NET 8 Web API, application/domain/infrastructure projects, EF Core migrations, tests |
| `frontend/` | React + Vite + TypeScript SPA ([frontend README](frontend/README.md)) |

## Prerequisites

- .NET 8 SDK
- Node.js 20+
- SQL Server (Docker, LocalDB, or another local instance)
- EF Core CLI: `dotnet tool install --global dotnet-ef`

## Backend setup

From `backend/`:

```bash
cp TaskManagement.Api/appsettings.Development.example.json TaskManagement.Api/appsettings.Development.json
dotnet ef database update --project TaskManagement.Infrastructure --startup-project TaskManagement.Api
dotnet run --project TaskManagement.Api
```

- API: [http://localhost:5296](http://localhost:5296)
- Swagger: [http://localhost:5296/swagger](http://localhost:5296/swagger)

## Frontend setup

From `frontend/TaskManagement.Web/`:

```bash
cp .env.example .env
npm install
npm run dev
```

- App: [http://localhost:5173](http://localhost:5173)

In development, `/api` is proxied to `BACKEND_URL` in `.env` (default `http://localhost:5296`). See [frontend/README.md](frontend/README.md) for environment variables and API details.

Override for a single run without editing files:

```bash
BACKEND_URL=http://localhost:5296 npm run dev
```

## Tests

**Backend** — from `backend/`:

```bash
dotnet test TaskManagement.sln --nologo
```

**Frontend** — from `frontend/TaskManagement.Web/`:

```bash
npm run build
npm run lint
```

## Features

- List tasks with status and priority filters
- Create, edit, and soft-delete tasks
- Priority visual indicators
- Task summary grouped by status and priority
- Global API exception handling
- EF Core Code First migrations and seed data
