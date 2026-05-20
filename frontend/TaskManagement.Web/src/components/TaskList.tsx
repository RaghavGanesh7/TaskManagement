import { useTasks } from '../hooks/useTasks';
import { TaskFilters } from './TaskFilters';
import { TaskTable } from './TaskTable';

export function TaskList() {
  const { tasks, isLoading, error, filters, setFilters } = useTasks();

  return (
    <section aria-label="Task list">
      <TaskFilters filters={filters} onChange={setFilters} />
      <TaskTable
        tasks={tasks}
        isLoading={isLoading}
        error={error as Error | null}
      />
    </section>
  );
}
