import { useQuery } from '@tanstack/react-query';
import { authApi } from '@api/authApi';
import { useAuth } from '../auth/AuthContext';

export const currentUserQueryKey = ['currentUser'] as const;

export function useCurrentUser() {
  const { token } = useAuth();
  return useQuery({
    queryKey: currentUserQueryKey,
    queryFn:  () => authApi.me(),
    enabled:   !!token,
    staleTime: 5 * 60 * 1000,
  });
}
