import { z } from 'zod';

export const TaskItemStatus = {
  ToDo: 1,
  InProgress: 2,
  Done: 3,
} as const satisfies Record<string, 1 | 2 | 3>;

export const TaskPriority = {
  Low: 1,
  Medium: 2,
  High: 3,
  Critical: 4,
} as const satisfies Record<string, 1 | 2 | 3 | 4>;

const taskItemStatusSchema = z.union([
  z.literal(TaskItemStatus.ToDo),
  z.literal(TaskItemStatus.InProgress),
  z.literal(TaskItemStatus.Done),
]);

const taskPrioritySchema = z.union([
  z.literal(TaskPriority.Low),
  z.literal(TaskPriority.Medium),
  z.literal(TaskPriority.High),
  z.literal(TaskPriority.Critical),
]);

export const taskResponseSchema = z.object({
  id: z.number().int().positive(),
  title: z.string(),
  description: z.string(),
  status: taskItemStatusSchema,
  priority: taskPrioritySchema,
  assignedTo: z.string(),
  createdDate: z.string().datetime({ offset: true }),
  modifiedDate: z.string().datetime({ offset: true }),
  isDeleted: z.boolean(),
});

export const createTaskRequestSchema = z.object({
  title: z.string().trim().min(1).max(200),
  description: z.string().max(2000).nullable().optional(),
  status: taskItemStatusSchema.optional(),
  priority: taskPrioritySchema.optional(),
  assignedTo: z.string().max(256).nullable().optional(),
});

export const updateTaskRequestSchema = z.object({
  title: z.string().trim().min(1).max(200),
  description: z.string().max(2000).nullable().optional(),
  status: taskItemStatusSchema,
  priority: taskPrioritySchema,
  assignedTo: z.string().max(256).nullable().optional(),
});

export const taskSummarySchema = z.object({
  status: z.string(),
  priority: z.string(),
  count: z.number().int().nonnegative(),
});

export type TaskItemStatus = (typeof TaskItemStatus)[keyof typeof TaskItemStatus];
export type TaskPriority = (typeof TaskPriority)[keyof typeof TaskPriority];
export type TaskResponse = z.infer<typeof taskResponseSchema>;
export type CreateTaskRequest = z.infer<typeof createTaskRequestSchema>;
export type UpdateTaskRequest = z.infer<typeof updateTaskRequestSchema>;
export type TaskSummary = z.infer<typeof taskSummarySchema>;
