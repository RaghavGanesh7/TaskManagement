# Frontend

React SPA for Task Management with login/register support. App root: [`TaskManagement.Web/`](TaskManagement.Web/).

## Stack

- React 19, TypeScript, Vite
- TanStack Query, Zod, CSS Modules
- JWT bearer token auth against the .NET API

## Setup

```bash
cd frontend/TaskManagement.Web
cp .env.example .env
npm install
npm run dev
```

App: [http://localhost:5173](http://localhost:5173)

## Environment

Copy `.env.example` to `.env`:

| Variable | Purpose |
|----------|---------|
| `BACKEND_URL` | Vite dev proxy target (e.g. `http://localhost:5296`) |
| `VITE_API_BASE_URL` | Browser API base path (default `/api`) |

Restart `npm run dev` after changing `.env`.

Shell override (no file edit):

```bash
BACKEND_URL=http://localhost:5296 npm run dev
```

## Commands

| Command | Description |
|---------|-------------|
| `npm run dev` | Dev server |
| `npm run build` | Type-check and production build |
| `npm run lint` | ESLint |
| `npm run test:run` | Run Vitest once |
| `npm run preview` | Preview production build |

## Project layout

```
TaskManagement.Web/
├── src/
│   ├── api/          # API client and errors
│   ├── auth/         # Auth provider and token storage
│   ├── components/   # Task UI
│   ├── hooks/        # React Query and form state
│   ├── schemas/      # Zod schemas and types
│   ├── App.tsx
│   └── main.tsx
├── .env.example
└── vite.config.ts
```

## API integration

Local requests go to `/api` (proxied to the backend). Responses are validated with Zod before use.

The app stores the JWT returned by login/register and sends it on API requests as:

```http
Authorization: Bearer <token>
```

If the API returns `401 Unauthorized`, the token is cleared and the login screen is shown again.

| UI action | Endpoint |
|-----------|----------|
| Register | `POST /api/auth/register` |
| Login | `POST /api/auth/login` |
| Load current user | `GET /api/auth/me` |
| Load tasks | `GET /api/tasks` |
| Filter tasks | `GET /api/tasks?status=&priority=` |
| Create task | `POST /api/tasks` |
| Update task | `PUT /api/tasks/{id}` |
| Delete task | `DELETE /api/tasks/{id}` |
| Load summary | `GET /api/tasks/summary` |

Task endpoints require a valid token. Start the backend first, then register or sign in from the app at [http://localhost:5173](http://localhost:5173).
