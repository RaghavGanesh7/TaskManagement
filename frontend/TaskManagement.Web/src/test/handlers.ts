import { http, HttpResponse } from 'msw';
import { setupServer } from 'msw/node';

export const SAMPLE_TASKS = [
  {
    id: 1,
    title: 'Fix login bug',
    description: '',
    status: 1,
    priority: 3,
    assignedTo: 'Alice',
    createdDate: '2024-01-01T00:00:00+00:00',
    modifiedDate: '2024-01-02T00:00:00+00:00',
    isDeleted: false,
  },
  {
    id: 2,
    title: 'Write release notes',
    description: '',
    status: 2,
    priority: 1,
    assignedTo: '',
    createdDate: '2024-01-03T00:00:00+00:00',
    modifiedDate: '2024-01-04T00:00:00+00:00',
    isDeleted: false,
  },
];

export const handlers = [
  http.get('/api/tasks', () => HttpResponse.json(SAMPLE_TASKS)),
  http.get('/api/tasks/summary', () => HttpResponse.json([])),
  http.post('/api/tasks', async ({ request }) => {
    const body = (await request.json()) as Record<string, unknown>;
    return HttpResponse.json(
      {
        id: 99,
        title: body['title'],
        description: body['description'] ?? '',
        status: body['status'] ?? 1,
        priority: body['priority'] ?? 2,
        assignedTo: body['assignedTo'] ?? '',
        createdDate: '2024-06-01T00:00:00+00:00',
        modifiedDate: '2024-06-01T00:00:00+00:00',
        isDeleted: false,
      },
      { status: 201 },
    );
  }),
  http.delete('/api/tasks/:id', () => new HttpResponse(null, { status: 204 })),
];

export const server = setupServer(...handlers);
