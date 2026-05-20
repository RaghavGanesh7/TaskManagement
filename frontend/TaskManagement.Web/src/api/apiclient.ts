import { z } from 'zod';
import { clearToken, getToken } from '../auth/authStore';
import {
  taskResponseSchema,
  taskSummarySchema,
  type CreateTaskRequest,
  type TaskItemStatus,
  type TaskPriority,
  type TaskResponse,
  type TaskSummary,
  type UpdateTaskRequest,
} from '@schemas/task';
import { ApiError } from './error';

const BASE_URL = (import.meta.env.VITE_API_BASE_URL as string | undefined) ?? '/api';

export async function request<T>(path: string, schema: z.ZodType<T>, init?: RequestInit): Promise<T> {
  const token = getToken();
  const res = await fetch(`${BASE_URL}${path}`, {
    ...init,
    headers: {
      'Content-Type': 'application/json',
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...init?.headers,
    },
  });

  if (res.status === 401) {
    clearToken();
    window.dispatchEvent(new Event('auth:unauthorized'));
    const body = await res.json().catch(() => ({ status: 401, title: 'Unauthorized', detail: '' }));
    throw new ApiError(body);
  }

  if (!res.ok) {
    const body = await res.json().catch(() => ({
      status: res.status,
      title: res.statusText,
      detail: '',
    }));
    throw new ApiError(body);
  }

  const json = await res.json();
  return schema.parse(json);
}

async function requestVoid(path: string, init?: RequestInit): Promise<void> {
  const token = getToken();
  const res = await fetch(`${BASE_URL}${path}`, {
    ...init,
    headers: {
      'Content-Type': 'application/json',
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...init?.headers,
    },
  });

  if (res.status === 401) {
    clearToken();
    window.dispatchEvent(new Event('auth:unauthorized'));
    const body = await res.json().catch(() => ({ status: 401, title: 'Unauthorized', detail: '' }));
    throw new ApiError(body);
  }

  if (!res.ok) {
    const body = await res.json().catch(() => ({
      status: res.status,
      title: res.statusText,
      detail: '',
    }));
    throw new ApiError(body);
  }
}

export const tasksApi = {
  getAll(filters?: { status?: TaskItemStatus; priority?: TaskPriority }): Promise<TaskResponse[]> {
    const params = new URLSearchParams();
    if (filters?.status !== undefined) params.set('status', String(filters.status));
    if (filters?.priority !== undefined) params.set('priority', String(filters.priority));
    const query = params.size > 0 ? `?${params.toString()}` : '';
    return request(`/tasks${query}`, z.array(taskResponseSchema));
  },

  getSummary(): Promise<TaskSummary[]> {
    return request('/tasks/summary', z.array(taskSummarySchema));
  },

  getById(id: number): Promise<TaskResponse> {
    return request(`/tasks/${id}`, taskResponseSchema);
  },

  create(data: CreateTaskRequest): Promise<TaskResponse> {
    return request('/tasks', taskResponseSchema, {
      method: 'POST',
      body: JSON.stringify(data),
    });
  },

  update(id: number, data: UpdateTaskRequest): Promise<TaskResponse> {
    return request(`/tasks/${id}`, taskResponseSchema, {
      method: 'PUT',
      body: JSON.stringify(data),
    });
  },

  delete(id: number): Promise<void> {
    return requestVoid(`/tasks/${id}`, { method: 'DELETE' });
  },
};
