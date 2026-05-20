import { useEffect, useRef } from 'react';
import type { TaskResponse, UpdateTaskRequest } from '@schemas/task';
import { useTasks } from '../hooks/useTasks';
import { TaskForm } from './TaskForm';
import styles from './TaskFormModal.module.css';

interface TaskFormModalProps {
  open: boolean;
  onClose: () => void;
  task?: TaskResponse;
}

export function TaskFormModal({ open, onClose, task }: TaskFormModalProps) {
  const dialogRef = useRef<HTMLDialogElement>(null);
  const { createTask, updateTask, isCreating, isUpdating } = useTasks();
  const isSubmitting = task ? isUpdating : isCreating;

  useEffect(() => {
    const dialog = dialogRef.current;
    if (!dialog) return;
    if (open) {
      if (!dialog.open) dialog.showModal();
    } else {
      if (dialog.open) dialog.close();
    }
  }, [open]);

  useEffect(() => {
    const dialog = dialogRef.current;
    if (!dialog) return;
    dialog.addEventListener('close', onClose);
    return () => dialog.removeEventListener('close', onClose);
  }, [onClose]);

  function handleBackdropClick(e: React.MouseEvent<HTMLDialogElement>) {
    const rect = dialogRef.current?.getBoundingClientRect();
    if (!rect) return;
    const clickedOutside =
      e.clientX < rect.left ||
      e.clientX > rect.right ||
      e.clientY < rect.top  ||
      e.clientY > rect.bottom;
    if (clickedOutside) onClose();
  }

  async function handleSubmit(data: UpdateTaskRequest) {
    if (task) {
      await updateTask(task.id, data);
    } else {
      await createTask(data);
    }
  }

  const isEdit  = task !== undefined;
  const heading = isEdit ? 'Edit Task' : 'Create Task';
  const label   = isEdit ? 'Save Changes' : 'Create Task';

  return (
    <dialog
      ref={dialogRef}
      className={styles.dialog}
      aria-label={heading}
      onClick={handleBackdropClick}
    >
      <div className={styles.header}>
        <h2 className={styles.title}>{heading}</h2>
        <button
          type="button"
          className={styles.closeBtn}
          aria-label="Close"
          onClick={onClose}
        >
          ✕
        </button>
      </div>

      <div className={styles.body}>
        <TaskForm
          key={task?.id ?? 'create'}
          task={task}
          onSuccess={onClose}
          onCancel={onClose}
          submitLabel={label}
          isSubmitting={isSubmitting}
          onSubmit={handleSubmit}
        />
      </div>
    </dialog>
  );
}
