import { useState } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { tasksApi } from '@api/apiclient';
import type {
  CreateTaskRequest,
  TaskItemStatus,
  TaskPriority,
  TaskResponse,
  UpdateTaskRequest,
} from '@schemas/task';

export interface TaskFilters {
  status?: TaskItemStatus;
  priority?: TaskPriority;
}

export const taskQueryKeys = {
  all: () => ['tasks'] as const,
  list: (filters: TaskFilters) => ['tasks', 'list', filters] as const,
  summary: () => ['tasks', 'summary'] as const,
};

export function useTasks(initialFilters: TaskFilters = {}) {
  const queryClient = useQueryClient();
  const [filters, setFilters] = useState<TaskFilters>(initialFilters);

  // ── Fetch ──────────────────────────────────────────────────────────────────

  const { data: tasks = [], isLoading, isFetching, error } = useQuery({
    queryKey: taskQueryKeys.list(filters),
    queryFn: () => tasksApi.getAll(filters),
  });

  // ── Create ─────────────────────────────────────────────────────────────────

  const createMutation = useMutation({
    mutationFn: (data: CreateTaskRequest) => tasksApi.create(data),
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: taskQueryKeys.all() });
    },
  });

  // ── Update (optimistic) ────────────────────────────────────────────────────

  const updateMutation = useMutation({
    mutationFn: ({ id, data }: { id: number; data: UpdateTaskRequest }) =>
      tasksApi.update(id, data),

    onMutate: async ({ id, data }) => {
      const key = taskQueryKeys.list(filters);
      await queryClient.cancelQueries({ queryKey: key });
      const previous = queryClient.getQueryData<TaskResponse[]>(key);

      queryClient.setQueryData<TaskResponse[]>(key, (old) =>
        old?.map((t) =>
          t.id === id
            ? {
                ...t,
                title: data.title,
                description: data.description ?? t.description,
                status: data.status,
                priority: data.priority,
                assignedTo: data.assignedTo ?? t.assignedTo,
                modifiedDate: new Date().toISOString(),
              }
            : t,
        ),
      );

      return { previous };
    },

    onError: (_err, _vars, context) => {
      if (context?.previous !== undefined) {
        queryClient.setQueryData(taskQueryKeys.list(filters), context.previous);
      }
    },

    onSettled: () => {
      void queryClient.invalidateQueries({ queryKey: taskQueryKeys.list(filters) });
    },
  });

  // ── Delete (optimistic) ────────────────────────────────────────────────────

  const deleteMutation = useMutation({
    mutationFn: (id: number) => tasksApi.delete(id),

    onMutate: async (id) => {
      const key = taskQueryKeys.list(filters);
      await queryClient.cancelQueries({ queryKey: key });
      const previous = queryClient.getQueryData<TaskResponse[]>(key);

      queryClient.setQueryData<TaskResponse[]>(key, (old) =>
        old?.filter((t) => t.id !== id),
      );

      return { previous };
    },

    onError: (_err, _id, context) => {
      if (context?.previous !== undefined) {
        queryClient.setQueryData(taskQueryKeys.list(filters), context.previous);
      }
    },

    onSettled: () => {
      void queryClient.invalidateQueries({ queryKey: taskQueryKeys.list(filters) });
    },
  });

  // ── Public API ─────────────────────────────────────────────────────────────

  return {
    tasks,
    isLoading,
    isFetching,
    error,
    filters,
    setFilters,
    createTask: (data: CreateTaskRequest) => createMutation.mutateAsync(data),
    updateTask: (id: number, data: UpdateTaskRequest) =>
      updateMutation.mutateAsync({ id, data }),
    deleteTask: (id: number) => deleteMutation.mutateAsync(id),
    isCreating: createMutation.isPending,
    isUpdating: updateMutation.isPending,
    isDeleting: deleteMutation.isPending,
  };
}
