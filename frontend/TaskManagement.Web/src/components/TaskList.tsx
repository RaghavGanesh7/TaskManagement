import { useState } from 'react';
import type { TaskResponse } from '@schemas/task';
import { useTasks } from '../hooks/useTasks';
import { TaskFilters } from './TaskFilters';
import { TaskFormModal } from './TaskFormModal';
import { TaskTable } from './TaskTable';
import styles from './TaskList.module.css';

export function TaskList() {
  const { tasks, isLoading, error, filters, setFilters } = useTasks();
  const [modalOpen, setModalOpen]     = useState(false);
  const [editingTask, setEditingTask] = useState<TaskResponse | undefined>();

  function openCreate() {
    setEditingTask(undefined);
    setModalOpen(true);
  }

  function openEdit(task: TaskResponse) {
    setEditingTask(task);
    setModalOpen(true);
  }

  function closeModal() {
    setModalOpen(false);
  }

  return (
    <section aria-label="Task list">
      <div className={styles.toolbar}>
        <TaskFilters filters={filters} onChange={setFilters} />
        <button className={styles.newTaskBtn} onClick={openCreate}>
          + New Task
        </button>
      </div>

      <TaskTable
        tasks={tasks}
        isLoading={isLoading}
        error={error as Error | null}
        onEdit={openEdit}
      />

      <TaskFormModal open={modalOpen} onClose={closeModal} task={editingTask} />
    </section>
  );
}
