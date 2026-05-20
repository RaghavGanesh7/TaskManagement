import { screen } from '@testing-library/react';
import { afterEach, describe, expect, it } from 'vitest';
import { renderWithProviders } from './test/utils';
import { clearToken, setToken } from './auth/authStore';
import { App } from './App';

afterEach(() => {
  clearToken();
});

// ── Unauthenticated ────────────────────────────────────────────────────────────

describe('unauthenticated', () => {
  it('shows the login form when no token is stored', () => {
    renderWithProviders(<App />);
    expect(screen.getByRole('heading', { name: /sign in/i, level: 2 })).toBeInTheDocument();
  });

  it('does not render the task table when unauthenticated', () => {
    renderWithProviders(<App />);
    expect(screen.queryByRole('table')).not.toBeInTheDocument();
  });
});

// ── Authenticated ──────────────────────────────────────────────────────────────

describe('authenticated', () => {
  it('shows the task table when a token is stored', async () => {
    setToken('mock-jwt');
    renderWithProviders(<App />);
    expect(await screen.findByRole('table', { name: /tasks/i })).toBeInTheDocument();
  });

  it('displays the sign-out button when authenticated', async () => {
    setToken('mock-jwt');
    renderWithProviders(<App />);
    expect(await screen.findByRole('button', { name: /sign out/i })).toBeInTheDocument();
  });

  it('displays the current user display name from the me endpoint', async () => {
    setToken('mock-jwt');
    renderWithProviders(<App />);
    expect(await screen.findByText('Alice')).toBeInTheDocument();
  });
});
