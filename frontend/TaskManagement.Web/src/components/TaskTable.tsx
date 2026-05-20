import type { TaskResponse } from '@schemas/task';
import { isApiError } from '@api/error';
import { PriorityBadge } from './PriorityBadge';
import { StatusBadge } from './StatusBadge';
import styles from './TaskTable.module.css';

const DATE_FORMAT = new Intl.DateTimeFormat('en-GB', {
  day: 'numeric',
  month: 'short',
  year: 'numeric',
});

function formatDate(iso: string) {
  return DATE_FORMAT.format(new Date(iso));
}

// ── Skeleton ──────────────────────────────────────────────────────────────────

function SkeletonRow() {
  return (
    <tr>
      <td>
        <div className={`${styles.skeletonCell} ${styles.skeletonWide}`} />
      </td>
      <td>
        <div className={`${styles.skeletonCell} ${styles.skeletonMid}`} />
      </td>
      <td>
        <div className={`${styles.skeletonCell} ${styles.skeletonShort}`} />
      </td>
      <td>
        <div className={`${styles.skeletonCell} ${styles.skeletonMid}`} />
      </td>
      <td>
        <div className={`${styles.skeletonCell} ${styles.skeletonShort}`} />
      </td>
      <td />
    </tr>
  );
}

// ── Empty state ───────────────────────────────────────────────────────────────

function EmptyState() {
  return (
    <tr>
      <td colSpan={6}>
        <div className={styles.empty}>
          <div className={styles.emptyIcon} aria-hidden="true">📋</div>
          <p className={styles.emptyTitle}>No tasks found</p>
          <p className={styles.emptyText}>Try adjusting your filters or create a new task.</p>
        </div>
      </td>
    </tr>
  );
}

// ── Props ─────────────────────────────────────────────────────────────────────

interface TaskTableProps {
  tasks: TaskResponse[];
  isLoading: boolean;
  error: Error | null;
  onEdit?: (task: TaskResponse) => void;
  onDelete?: (task: TaskResponse) => void;
}

// ── Component ─────────────────────────────────────────────────────────────────

export function TaskTable({ tasks, isLoading, error, onEdit, onDelete }: TaskTableProps) {
  if (error) {
    const title  = isApiError(error) ? error.title  : 'Something went wrong';
    const detail = isApiError(error) ? error.detail : error.message;

    return (
      <div role="alert" className={styles.error}>
        <span className={styles.errorIcon} aria-hidden="true">⚠</span>
        <div>
          <p className={styles.errorTitle}>{title}</p>
          {detail && <p className={styles.errorDetail}>{detail}</p>}
        </div>
      </div>
    );
  }

  return (
    <div className={styles.wrapper}>
      <table className={styles.table} aria-label="Tasks" aria-busy={isLoading}>
        <thead>
          <tr>
            <th scope="col">Task</th>
            <th scope="col">Status</th>
            <th scope="col">Priority</th>
            <th scope="col">Assigned To</th>
            <th scope="col">Modified</th>
            <th scope="col"><span className={styles.srOnly}>Actions</span></th>
          </tr>
        </thead>
        <tbody>
          {isLoading ? (
            <>
              <SkeletonRow />
              <SkeletonRow />
              <SkeletonRow />
              <SkeletonRow />
              <SkeletonRow />
            </>
          ) : tasks.length === 0 ? (
            <EmptyState />
          ) : (
            tasks.map((task) => (
              <tr key={task.id}>
                <td>
                  <p className={styles.taskTitle}>{task.title}</p>
                  {task.description && (
                    <p className={styles.taskDesc}>{task.description}</p>
                  )}
                </td>
                <td>
                  <StatusBadge status={task.status} />
                </td>
                <td>
                  <PriorityBadge priority={task.priority} />
                </td>
                <td>{task.assignedTo || '—'}</td>
                <td>{formatDate(task.modifiedDate)}</td>
                <td>
                  <div className={styles.rowActions}>
                    <button
                      className={styles.editBtn}
                      aria-label={`Edit ${task.title}`}
                      onClick={() => onEdit?.(task)}
                    >
                      Edit
                    </button>
                    <button
                      className={styles.deleteBtn}
                      aria-label={`Delete ${task.title}`}
                      onClick={() => onDelete?.(task)}
                    >
                      Delete
                    </button>
                  </div>
                </td>
              </tr>
            ))
          )}
        </tbody>
      </table>
    </div>
  );
}
