import { screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { afterEach, describe, expect, it } from 'vitest';
import { renderWithProviders } from '../test/utils';
import { clearToken, getToken, setToken } from './authStore';
import { useAuth } from './AuthContext';

afterEach(() => {
  clearToken();
});

function AuthConsumer() {
  const { token, login, logout } = useAuth();
  return (
    <>
      <span data-testid="token">{token ?? 'none'}</span>
      <button onClick={() => login('tok123')}>Login</button>
      <button onClick={logout}>Logout</button>
    </>
  );
}

// ── Initial state ──────────────────────────────────────────────────────────────

describe('initial state', () => {
  it('shows no token when localStorage is empty', () => {
    renderWithProviders(<AuthConsumer />);
    expect(screen.getByTestId('token').textContent).toBe('none');
  });
});

// ── login() ────────────────────────────────────────────────────────────────────

describe('login()', () => {
  it('updates token state and persists to localStorage', async () => {
    const user = userEvent.setup();
    renderWithProviders(<AuthConsumer />);

    await user.click(screen.getByRole('button', { name: /login/i }));

    expect(screen.getByTestId('token').textContent).toBe('tok123');
    expect(getToken()).toBe('tok123');
  });
});

// ── logout() ───────────────────────────────────────────────────────────────────

describe('logout()', () => {
  it('clears token from state and localStorage', async () => {
    setToken('existing-token');
    const user = userEvent.setup();
    renderWithProviders(<AuthConsumer />);

    await user.click(screen.getByRole('button', { name: /logout/i }));

    expect(screen.getByTestId('token').textContent).toBe('none');
    expect(getToken()).toBeNull();
  });
});

// ── auth:unauthorized event ────────────────────────────────────────────────────

describe('auth:unauthorized event', () => {
  it('triggers logout when the event is dispatched', async () => {
    setToken('existing-token');
    renderWithProviders(<AuthConsumer />);

    window.dispatchEvent(new Event('auth:unauthorized'));

    await waitFor(() => {
      expect(screen.getByTestId('token').textContent).toBe('none');
    });
    expect(getToken()).toBeNull();
  });
});
