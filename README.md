# Task Management

Full-stack task management application with a .NET Web API backend, SQL Server data store, JWT authentication, and React frontend.
<img width="1236" height="683" alt="image" src="https://github.com/user-attachments/assets/f40e9b3a-d7bc-4c5a-9185-0a6736b76dff" />
<img width="1290" height="906" alt="image" src="https://github.com/user-attachments/assets/51d3d9f6-b002-43ea-8107-a40a10c422a6" />
<img width="1281" height="920" alt="image" src="https://github.com/user-attachments/assets/ac23acdd-e0e3-42dc-83fd-7b931d40ce7b" />
## Project structure

| Path | Description |
|------|-------------|
| `backend/` | .NET 8 Web API, JWT auth, application/domain/infrastructure projects, EF Core migrations, tests |
| `frontend/` | React + Vite + TypeScript SPA with login/register flow ([frontend README](frontend/README.md)) |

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

Set a strong `Jwt:SecretKey` in local/user secrets or environment-specific config before running outside local development.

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
npm run test:run
npm run build
npm run lint
```

## Features

- Register and sign in with JWT bearer authentication
- Protected task API endpoints
- List tasks with status and priority filters
- Create, edit, and soft-delete tasks
- Priority visual indicators
- Task summary grouped by status and priority
- Global API exception handling
- EF Core Code First migrations and seed data

## Auth flow

1. Register or sign in through the React app.
2. The backend returns a JWT access token.
3. The frontend stores the token and sends it as `Authorization: Bearer <token>` for task API requests.
4. The backend rejects missing or invalid tokens with `401 Unauthorized`.



