import { TaskItemStatus, TaskPriority, createTaskRequestSchema, updateTaskRequestSchema } from '@schemas/task';
import type { TaskResponse, UpdateTaskRequest } from '@schemas/task';
import { CREATE_DEFAULTS, useTaskForm } from '../hooks/useTaskForm';
import styles from './TaskFormModal.module.css';

interface TaskFormProps {
  task?: TaskResponse;
  onSuccess: () => void;
  onCancel: () => void;
  submitLabel: string;
  isSubmitting: boolean;
  onSubmit: (data: UpdateTaskRequest) => Promise<void>;
}

export function TaskForm({ task, onSuccess, onCancel, submitLabel, isSubmitting, onSubmit }: TaskFormProps) {
  const defaultValues = task
    ? {
        title:       task.title,
        description: task.description,
        status:      task.status,
        priority:    task.priority,
        assignedTo:  task.assignedTo,
      }
    : CREATE_DEFAULTS;

  const schema = task ? updateTaskRequestSchema : createTaskRequestSchema;

  const { values, fieldErrors, apiError, handleSubmit, setValue } = useTaskForm({
    defaultValues,
    schema,
    onSubmit,
    onSuccess,
  });

  const id = task?.id ?? 'new';

  return (
    <form className={styles.form} onSubmit={(e) => { void handleSubmit(e); }} noValidate>
      {apiError && (
        <div role="alert" className={styles.errorBanner}>
          <span aria-hidden="true">⚠</span>
          <span>{apiError}</span>
        </div>
      )}

      {/* Title */}
      <div className={styles.field}>
        <label htmlFor={`${id}-title`}>Title</label>
        <input
          id={`${id}-title`}
          type="text"
          value={values.title}
          maxLength={200}
          aria-required="true"
          aria-describedby={fieldErrors.title ? `${id}-title-err` : undefined}
          aria-invalid={fieldErrors.title ? 'true' : undefined}
          onChange={(e) => setValue('title', e.target.value)}
        />
        {fieldErrors.title && (
          <span id={`${id}-title-err`} role="alert" className={styles.fieldError}>
            {fieldErrors.title}
          </span>
        )}
      </div>

      {/* Description */}
      <div className={styles.field}>
        <label htmlFor={`${id}-description`}>Description</label>
        <textarea
          id={`${id}-description`}
          rows={3}
          value={values.description}
          maxLength={2000}
          aria-describedby={fieldErrors.description ? `${id}-description-err` : undefined}
          aria-invalid={fieldErrors.description ? 'true' : undefined}
          onChange={(e) => setValue('description', e.target.value)}
        />
        {fieldErrors.description && (
          <span id={`${id}-description-err`} role="alert" className={styles.fieldError}>
            {fieldErrors.description}
          </span>
        )}
      </div>

      {/* Status + Priority side by side */}
      <div className={styles.row}>
        <div className={styles.field}>
          <label htmlFor={`${id}-status`}>Status</label>
          <select
            id={`${id}-status`}
            value={values.status}
            aria-describedby={fieldErrors.status ? `${id}-status-err` : undefined}
            aria-invalid={fieldErrors.status ? 'true' : undefined}
            onChange={(e) => setValue('status', Number(e.target.value) as TaskItemStatus)}
          >
            <option value={TaskItemStatus.ToDo}>To Do</option>
            <option value={TaskItemStatus.InProgress}>In Progress</option>
            <option value={TaskItemStatus.Done}>Done</option>
          </select>
          {fieldErrors.status && (
            <span id={`${id}-status-err`} role="alert" className={styles.fieldError}>
              {fieldErrors.status}
            </span>
          )}
        </div>

        <div className={styles.field}>
          <label htmlFor={`${id}-priority`}>Priority</label>
          <select
            id={`${id}-priority`}
            value={values.priority}
            aria-describedby={fieldErrors.priority ? `${id}-priority-err` : undefined}
            aria-invalid={fieldErrors.priority ? 'true' : undefined}
            onChange={(e) => setValue('priority', Number(e.target.value) as TaskPriority)}
          >
            <option value={TaskPriority.Low}>Low</option>
            <option value={TaskPriority.Medium}>Medium</option>
            <option value={TaskPriority.High}>High</option>
            <option value={TaskPriority.Critical}>Critical</option>
          </select>
          {fieldErrors.priority && (
            <span id={`${id}-priority-err`} role="alert" className={styles.fieldError}>
              {fieldErrors.priority}
            </span>
          )}
        </div>
      </div>

      {/* Assigned To */}
      <div className={styles.field}>
        <label htmlFor={`${id}-assignedTo`}>Assigned To</label>
        <input
          id={`${id}-assignedTo`}
          type="text"
          value={values.assignedTo}
          maxLength={256}
          aria-describedby={fieldErrors.assignedTo ? `${id}-assignedTo-err` : undefined}
          aria-invalid={fieldErrors.assignedTo ? 'true' : undefined}
          onChange={(e) => setValue('assignedTo', e.target.value)}
        />
        {fieldErrors.assignedTo && (
          <span id={`${id}-assignedTo-err`} role="alert" className={styles.fieldError}>
            {fieldErrors.assignedTo}
          </span>
        )}
      </div>

      <div className={styles.actions}>
        <button type="button" className={styles.cancelBtn} onClick={onCancel}>
          Cancel
        </button>
        <button type="submit" className={styles.submitBtn} disabled={isSubmitting}>
          {isSubmitting ? 'Saving…' : submitLabel}
        </button>
      </div>
    </form>
  );
}
