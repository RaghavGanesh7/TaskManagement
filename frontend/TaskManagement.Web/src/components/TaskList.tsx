import { useState } from 'react';
import type { TaskResponse } from '@schemas/task';
import { useTasks } from '../hooks/useTasks';
import { ConfirmDialog } from './ConfirmDialog';
import { TaskFilters } from './TaskFilters';
import { TaskFormModal } from './TaskFormModal';
import { TaskSummaryPanel } from './TaskSummaryPanel';
import { TaskTable } from './TaskTable';
import styles from './TaskList.module.css';

export function TaskList() {
  const { tasks, isLoading, error, filters, setFilters, deleteTask } = useTasks();

  // ── Create / edit modal ────────────────────────────────────────────────────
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

  // ── Delete confirm dialog ──────────────────────────────────────────────────
  const [confirmTaskId, setConfirmTaskId] = useState<number | null>(null);
  const taskToDelete = tasks.find((t) => t.id === confirmTaskId);

  function openDeleteConfirm(task: TaskResponse) { setConfirmTaskId(task.id); }
  function closeDeleteConfirm()                   { setConfirmTaskId(null);  }

  async function handleDeleteConfirm() {
    if (confirmTaskId === null) return;
    await deleteTask(confirmTaskId);
  }

  // ── Summary panel ──────────────────────────────────────────────────────────
  const [summaryOpen, setSummaryOpen] = useState(false);

  return (
    <section aria-label="Task list">
      <div className={styles.toolbar}>
        <TaskFilters
          filters={filters}
          onChange={setFilters}
          onShowSummary={() => setSummaryOpen(true)}
        />
        <button className={styles.newTaskBtn} onClick={openCreate}>
          + New Task
        </button>
      </div>

      <TaskTable
        tasks={tasks}
        isLoading={isLoading}
        error={error as Error | null}
        onEdit={openEdit}
        onDelete={openDeleteConfirm}
      />

      <TaskFormModal open={modalOpen} onClose={() => setModalOpen(false)} task={editingTask} />

      <ConfirmDialog
        open={confirmTaskId !== null}
        onClose={closeDeleteConfirm}
        onConfirm={handleDeleteConfirm}
        title="Delete Task"
        message={`Are you sure you want to delete "${taskToDelete?.title ?? ''}"? This action cannot be undone.`}
        confirmLabel="Delete"
      />

      <TaskSummaryPanel open={summaryOpen} onClose={() => setSummaryOpen(false)} />
    </section>
  );
}
