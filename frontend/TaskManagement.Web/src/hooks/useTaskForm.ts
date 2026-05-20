import { useState } from 'react';
import type { z } from 'zod';
import { isApiError } from '@api/error';
import { TaskItemStatus, TaskPriority } from '@schemas/task';
import type { CreateTaskRequest, UpdateTaskRequest } from '@schemas/task';

export interface TaskFormValues {
  title: string;
  description: string;
  status: TaskItemStatus;
  priority: TaskPriority;
  assignedTo: string;
}

type FieldErrors = Partial<Record<keyof TaskFormValues, string>>;

export const CREATE_DEFAULTS: TaskFormValues = {
  title: '',
  description: '',
  status: TaskItemStatus.ToDo,
  priority: TaskPriority.Medium,
  assignedTo: '',
};

interface UseTaskFormOptions {
  defaultValues: TaskFormValues;
  schema: z.ZodType<CreateTaskRequest | UpdateTaskRequest>;
  onSubmit: (data: UpdateTaskRequest) => Promise<void>;
  onSuccess: () => void;
}

export function useTaskForm({ defaultValues, schema, onSubmit, onSuccess }: UseTaskFormOptions) {
  const [values, setValues]           = useState<TaskFormValues>(defaultValues);
  const [fieldErrors, setFieldErrors] = useState<FieldErrors>({});
  const [apiError, setApiError]       = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  function setValue<K extends keyof TaskFormValues>(name: K, value: TaskFormValues[K]) {
    setValues((prev) => ({ ...prev, [name]: value }));
    if (fieldErrors[name]) {
      setFieldErrors((prev) => ({ ...prev, [name]: undefined }));
    }
  }

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    setFieldErrors({});
    setApiError(null);

    const payload = {
      ...values,
      description: values.description.trim() || null,
      assignedTo:  values.assignedTo.trim()  || null,
    };

    const result = schema.safeParse(payload);
    if (!result.success) {
      const errors: FieldErrors = {};
      for (const issue of result.error.issues) {
        const field = issue.path[0] as keyof TaskFormValues | undefined;
        if (field && !errors[field]) errors[field] = issue.message;
      }
      setFieldErrors(errors);
      return;
    }

    setIsSubmitting(true);
    try {
      await onSubmit(result.data as UpdateTaskRequest);
      onSuccess();
    } catch (err) {
      if (isApiError(err)) {
        setApiError(err.detail || err.title);
      } else {
        setApiError('An unexpected error occurred. Please try again.');
      }
    } finally {
      setIsSubmitting(false);
    }
  }

  function reset() {
    setValues(defaultValues);
    setFieldErrors({});
    setApiError(null);
  }

  return { values, fieldErrors, apiError, isSubmitting, setValue, handleSubmit, reset };
}
