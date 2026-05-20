import { useQuery } from '@tanstack/react-query';
import { tasksApi } from '@api/apiclient';
import { taskQueryKeys } from './useTasks';

export function useTaskSummary() {
  const { data: summary = [], isLoading, error } = useQuery({
    queryKey: taskQueryKeys.summary(),
    queryFn: () => tasksApi.getSummary(),
  });
  return { summary, isLoading, error };
}
