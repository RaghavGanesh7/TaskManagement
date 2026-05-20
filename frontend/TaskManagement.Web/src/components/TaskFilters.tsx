import { TaskItemStatus, TaskPriority } from '@schemas/task';
import type { TaskFilters } from '../hooks/useTasks';
import styles from './TaskFilters.module.css';

interface TaskFiltersProps {
  filters: TaskFilters;
  onChange: (filters: TaskFilters) => void;
  onShowSummary?: () => void;
}

export function TaskFilters({ filters, onChange, onShowSummary }: TaskFiltersProps) {
  function handleStatusChange(e: React.ChangeEvent<HTMLSelectElement>) {
    const value = e.target.value;
    onChange({
      ...filters,
      status: value === '' ? undefined : (Number(value) as TaskFilters['status']),
    });
  }

  function handlePriorityChange(e: React.ChangeEvent<HTMLSelectElement>) {
    const value = e.target.value;
    onChange({
      ...filters,
      priority: value === '' ? undefined : (Number(value) as TaskFilters['priority']),
    });
  }

  return (
    <div className={styles.bar} role="search" aria-label="Filter tasks">
      <div className={styles.field}>
        <label htmlFor="filter-status">Status</label>
        <select
          id="filter-status"
          value={filters.status ?? ''}
          onChange={handleStatusChange}
        >
          <option value="">All Statuses</option>
          <option value={TaskItemStatus.ToDo}>To Do</option>
          <option value={TaskItemStatus.InProgress}>In Progress</option>
          <option value={TaskItemStatus.Done}>Done</option>
        </select>
      </div>

      <div className={styles.field}>
        <label htmlFor="filter-priority">Priority</label>
        <select
          id="filter-priority"
          value={filters.priority ?? ''}
          onChange={handlePriorityChange}
        >
          <option value="">All Priorities</option>
          <option value={TaskPriority.Low}>Low</option>
          <option value={TaskPriority.Medium}>Medium</option>
          <option value={TaskPriority.High}>High</option>
          <option value={TaskPriority.Critical}>Critical</option>
        </select>
      </div>
      {onShowSummary && (
        <button className={styles.summaryBtn} onClick={onShowSummary}>
          📊 Summary
        </button>
      )}
    </div>
  );
}
