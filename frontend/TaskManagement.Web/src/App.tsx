import { useQueryClient } from '@tanstack/react-query';
import { useAuth } from './auth/AuthContext';
import { useCurrentUser } from './hooks/useCurrentUser';
import { LoginForm } from './components/LoginForm';
import { TaskList } from './components/TaskList';

export function App() {
  const { token, login, logout } = useAuth();
  const { data: currentUser }    = useCurrentUser();
  const queryClient              = useQueryClient();

  const handleLogout = () => {
    queryClient.clear();
    logout();
  };

  if (!token) {
    return (
      <main className="app-container">
        <h1>Task Management</h1>
        <LoginForm onSuccess={login} />
      </main>
    );
  }

  return (
    <main className="app-container">
      <header className="app-header">
        <h1>Task Management</h1>
        <div className="app-header-user">
          {currentUser && (
            <span className="app-header-identity">
              <strong>{currentUser.displayName}</strong>
              <span>{currentUser.email}</span>
            </span>
          )}
          <button onClick={handleLogout}>Sign out</button>
        </div>
      </header>
      <TaskList />
    </main>
  );
}
