# Frontend

React SPA for Task Management. The app lives in [`TaskManagement.Web/`](TaskManagement.Web/).

## Stack

- React 19 + TypeScript
- Vite
- Zod (API validation and types in `src/schemas/`)

## Commands

From `TaskManagement.Web/`:

```bash
npm install
npm run dev      # dev server
npm run build    # production build
npm run preview  # preview production build
npm run lint
```

## Project layout

```
TaskManagement.Web/
├── src/
│   ├── schemas/   # Zod schemas
│   ├── App.tsx
│   └── main.tsx
└── vite.config.ts
```

API integration and UI details will be documented here as they are added.
