# Frontend

React SPA for Task Management. App root: [`TaskManagement.Web/`](TaskManagement.Web/).

## Stack

- React 19, TypeScript, Vite
- TanStack Query, Zod, CSS Modules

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
| `npm run preview` | Preview production build |

## Project layout

```
TaskManagement.Web/
├── src/
│   ├── api/          # API client and errors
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

| UI action | Endpoint |
|-----------|----------|
| Load tasks | `GET /api/tasks` |
| Filter tasks | `GET /api/tasks?status=&priority=` |
| Create task | `POST /api/tasks` |
| Update task | `PUT /api/tasks/{id}` |
| Delete task | `DELETE /api/tasks/{id}` |
| Load summary | `GET /api/tasks/summary` |
