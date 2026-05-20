import type { TaskItemStatus } from '@schemas/task';

interface StatusConfig {
  label: string;
  color: string;
  bg: string;
}

const STATUS_CONFIG = {
  1: { label: 'To Do',       color: '#374151', bg: '#f3f4f6' },
  2: { label: 'In Progress', color: '#1d4ed8', bg: '#dbeafe' },
  3: { label: 'Done',        color: '#15803d', bg: '#dcfce7' },
} satisfies Record<TaskItemStatus, StatusConfig>;

interface StatusBadgeProps {
  status: TaskItemStatus;
}

export function StatusBadge({ status }: StatusBadgeProps) {
  const { label, color, bg } = STATUS_CONFIG[status];

  return (
    <span
      className="badge"
      style={{ color, backgroundColor: bg }}
      aria-label={`Status: ${label}`}
    >
      {label}
    </span>
  );
}
