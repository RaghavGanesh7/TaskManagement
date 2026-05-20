import type { TaskPriority } from '@schemas/task';

interface PriorityConfig {
  label: string;
  color: string;
  bg: string;
}

const PRIORITY_CONFIG = {
  1: { label: 'Low',      color: '#16a34a', bg: '#f0fdf4' },
  2: { label: 'Medium',   color: '#d97706', bg: '#fffbeb' },
  3: { label: 'High',     color: '#ea580c', bg: '#fff7ed' },
  4: { label: 'Critical', color: '#dc2626', bg: '#fef2f2' },
} satisfies Record<TaskPriority, PriorityConfig>;

interface PriorityBadgeProps {
  priority: TaskPriority;
}

export function PriorityBadge({ priority }: PriorityBadgeProps) {
  const { label, color, bg } = PRIORITY_CONFIG[priority];

  return (
    <span
      className="badge"
      style={{ color, backgroundColor: bg }}
      aria-label={`Priority: ${label}`}
    >
      <span aria-hidden="true">●</span>
      {label}
    </span>
  );
}
