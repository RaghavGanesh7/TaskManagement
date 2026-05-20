import { useEffect } from 'react';
import { isApiError } from '@api/error';
import { useTaskSummary } from '../hooks/useTaskSummary';
import styles from './TaskSummaryPanel.module.css';

interface StatConfig {
  key: string;
  label: string;
  color: string;
  bg: string;
}

const STATUS_ORDER: StatConfig[] = [
  { key: 'ToDo',       label: 'To Do',       color: '#374151', bg: '#f3f4f6' },
  { key: 'InProgress', label: 'In Progress', color: '#1d4ed8', bg: '#dbeafe' },
  { key: 'Done',       label: 'Done',        color: '#15803d', bg: '#dcfce7' },
];

const PRIORITY_ORDER: StatConfig[] = [
  { key: 'Low',      label: 'Low',      color: '#16a34a', bg: '#f0fdf4' },
  { key: 'Medium',   label: 'Medium',   color: '#d97706', bg: '#fffbeb' },
  { key: 'High',     label: 'High',     color: '#ea580c', bg: '#fff7ed' },
  { key: 'Critical', label: 'Critical', color: '#dc2626', bg: '#fef2f2' },
];

interface TaskSummaryPanelProps {
  open: boolean;
  onClose: () => void;
}

export function TaskSummaryPanel({ open, onClose }: TaskSummaryPanelProps) {
  const { summary, isLoading, error } = useTaskSummary();

  // Close on Escape
  useEffect(() => {
    if (!open) return;
    function handleKey(e: KeyboardEvent) {
      if (e.key === 'Escape') onClose();
    }
    document.addEventListener('keydown', handleKey);
    return () => document.removeEventListener('keydown', handleKey);
  }, [open, onClose]);

  const panelStyle: React.CSSProperties = {
    transform: open ? 'translateX(0)' : 'translateX(100%)',
  };

  // Aggregate flat summary rows
  const byStatus   = summary.reduce<Record<string, number>>((acc, r) => {
    acc[r.status] = (acc[r.status] ?? 0) + r.count;
    return acc;
  }, {});
  const byPriority = summary.reduce<Record<string, number>>((acc, r) => {
    acc[r.priority] = (acc[r.priority] ?? 0) + r.count;
    return acc;
  }, {});
  const total = summary.reduce((acc, r) => acc + r.count, 0);

  const isEmpty = !isLoading && !error && summary.length === 0;

  return (
    <>
      {/* Backdrop */}
      <div
        className={`${styles.overlay} ${open ? '' : styles.overlayHidden}`}
        aria-hidden="true"
        onClick={onClose}
      />

      {/* Panel */}
      <aside
        className={styles.panel}
        style={panelStyle}
        role="complementary"
        aria-label="Task Summary"
        aria-hidden={!open}
      >
        <div className={styles.header}>
          <h2 className={styles.title}>
            <span className={styles.titleIcon} aria-hidden="true">📊</span>
            Task Summary
          </h2>
          <button
            type="button"
            className={styles.closeBtn}
            aria-label="Close summary panel"
            onClick={onClose}
          >
            ✕
          </button>
        </div>

        <div className={styles.body}>
          {isLoading && (
            <>
              <div className={styles.skeletonCard} />
              <div className={styles.skeletonCard} />
              <div className={styles.skeletonCard} />
            </>
          )}

          {error && !isLoading && (
            <div role="alert" className={styles.errorBanner}>
              <span aria-hidden="true">⚠</span>
              <span>
                {isApiError(error) ? (error.detail || error.title) : 'Failed to load summary.'}
              </span>
            </div>
          )}

          {isEmpty && (
            <p className={styles.empty}>No summary data available.</p>
          )}

          {!isLoading && !error && summary.length > 0 && (
            <>
              {/* Total */}
              <div className={styles.totalCount}>
                <span className={styles.totalNumber}>{total}</span>
                <span className={styles.totalLabel}>tasks total</span>
              </div>

              {/* By Status */}
              <div className={styles.section}>
                <p className={styles.sectionTitle}>By Status</p>
                <div className={styles.statGrid}>
                  {STATUS_ORDER.map(({ key, label, color, bg }) => (
                    <div
                      key={key}
                      className={styles.statCard}
                      style={{ borderTopColor: color }}
                    >
                      <span
                        className={styles.statLabel}
                        style={{ color }}
                        title={label}
                      >
                        {label}
                      </span>
                      <span className={styles.statCount}>
                        {byStatus[key] ?? 0}
                      </span>
                    </div>
                  ))}
                </div>
              </div>

              {/* By Priority */}
              <div className={styles.section}>
                <p className={styles.sectionTitle}>By Priority</p>
                <div className={styles.statGrid}>
                  {PRIORITY_ORDER.map(({ key, label, color }) => (
                    <div
                      key={key}
                      className={styles.statCard}
                      style={{ borderTopColor: color }}
                    >
                      <span
                        className={styles.statLabel}
                        style={{ color }}
                        title={label}
                      >
                        {label}
                      </span>
                      <span className={styles.statCount}>
                        {byPriority[key] ?? 0}
                      </span>
                    </div>
                  ))}
                </div>
              </div>
            </>
          )}
        </div>
      </aside>
    </>
  );
}
