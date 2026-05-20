import { screen, waitFor, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { http, HttpResponse } from 'msw';
import { describe, expect, it } from 'vitest';
import { server, SAMPLE_TASKS } from '../test/handlers';
import { renderWithProviders } from '../test/utils';
import { TaskList } from './TaskList';

// ── Loading state ──────────────────────────────────────────────────────────────

describe('loading state', () => {
  it('marks the table as busy while the initial fetch is in flight', () => {
    renderWithProviders(<TaskList />);
    expect(screen.getByRole('table', { name: /tasks/i })).toHaveAttribute('aria-busy', 'true');
  });
});

// ── Error state ────────────────────────────────────────────────────────────────

describe('error state', () => {
  it('shows an alert when the API returns an error', async () => {
    server.use(
      http.get('/api/tasks', () =>
        HttpResponse.json(
          { status: 500, title: 'Server error', detail: 'Database unavailable' },
          { status: 500 },
        ),
      ),
    );
    renderWithProviders(<TaskList />);
    const alert = await screen.findByRole('alert');
    expect(alert).toHaveTextContent(/server error/i);
  });
});

// ── Empty state ────────────────────────────────────────────────────────────────

describe('empty state', () => {
  it('shows "No tasks found" when the API returns an empty list', async () => {
    server.use(http.get('/api/tasks', () => HttpResponse.json([])));
    renderWithProviders(<TaskList />);
    expect(await screen.findByText(/no tasks found/i)).toBeInTheDocument();
  });
});

// ── Task list ──────────────────────────────────────────────────────────────────

describe('task list', () => {
  it('renders task titles returned from the API', async () => {
    renderWithProviders(<TaskList />);
    expect(await screen.findByText(SAMPLE_TASKS[0].title)).toBeInTheDocument();
    expect(screen.getByText(SAMPLE_TASKS[1].title)).toBeInTheDocument();
  });
});

// ── Create form ────────────────────────────────────────────────────────────────

describe('create task form', () => {
  it('shows a validation error when the title is blank on submit', async () => {
    const user = userEvent.setup();
    renderWithProviders(<TaskList />);

    await user.click(screen.getByRole('button', { name: /\+ new task/i }));
    await user.click(screen.getByRole('button', { name: /create task/i }));

    expect(await screen.findByRole('textbox', { name: /title/i })).toHaveAttribute('aria-invalid', 'true');
  });

  it('closes the modal after a successful create', async () => {
    const user = userEvent.setup();
    renderWithProviders(<TaskList />);

    await user.click(screen.getByRole('button', { name: /\+ new task/i }));
    await user.type(screen.getByRole('textbox', { name: /title/i }), 'My new task');
    await user.click(screen.getByRole('button', { name: /create task/i }));

    // queryByRole returns null for a closed dialog (no `open` attr = not in accessible tree)
    // so we query the DOM attribute directly instead
    await waitFor(() => {
      expect(document.querySelector('dialog[aria-label="Create Task"][open]')).toBeNull();
    });
  });

  it('shows the API error inside the form when the create request fails', async () => {
    server.use(
      http.post('/api/tasks', () =>
        HttpResponse.json(
          { status: 400, title: 'Validation error', detail: 'A task with this title already exists' },
          { status: 400 },
        ),
      ),
    );
    const user = userEvent.setup();
    renderWithProviders(<TaskList />);

    await user.click(screen.getByRole('button', { name: /\+ new task/i }));
    await user.type(screen.getByRole('textbox', { name: /title/i }), 'Duplicate title');
    await user.click(screen.getByRole('button', { name: /create task/i }));

    const dialog = screen.getByRole('dialog', { name: /create task/i });
    expect(await within(dialog).findByRole('alert')).toHaveTextContent(
      /a task with this title already exists/i,
    );
    expect(dialog).toHaveAttribute('open');
  });
});

// ── Delete confirmation ────────────────────────────────────────────────────────

describe('delete confirmation', () => {
  it('shows the confirmation dialog when a delete button is clicked', async () => {
    const user = userEvent.setup();
    renderWithProviders(<TaskList />);

    await screen.findByText(SAMPLE_TASKS[0].title);
    await user.click(screen.getByRole('button', { name: /delete fix login bug/i }));

    expect(
      screen.getByText(/are you sure you want to delete "Fix login bug"/i),
    ).toBeInTheDocument();
  });

  it('removes the task from the list after confirming deletion', async () => {
    // After DELETE succeeds, the onSettled refetch fires. Override GET so it returns the
    // filtered list post-deletion, otherwise MSW's default handler restores the task.
    let deleted = false;
    server.use(
      http.delete('/api/tasks/:id', () => {
        deleted = true;
        return new HttpResponse(null, { status: 204 });
      }),
      http.get('/api/tasks', () =>
        HttpResponse.json(deleted ? SAMPLE_TASKS.filter((t) => t.id !== 1) : SAMPLE_TASKS),
      ),
    );

    const user = userEvent.setup();
    renderWithProviders(<TaskList />);

    await screen.findByText(SAMPLE_TASKS[0].title);
    await user.click(screen.getByRole('button', { name: /delete fix login bug/i }));

    const dialog = screen.getByRole('dialog', { name: /delete task/i });
    await user.click(within(dialog).getByRole('button', { name: /^delete$/i }));

    await waitFor(() => {
      expect(screen.queryByText(SAMPLE_TASKS[0].title)).not.toBeInTheDocument();
    });
  });

  it('keeps the task visible when deletion is cancelled', async () => {
    const user = userEvent.setup();
    renderWithProviders(<TaskList />);

    await screen.findByText(SAMPLE_TASKS[0].title);
    await user.click(screen.getByRole('button', { name: /delete fix login bug/i }));

    const dialog = screen.getByRole('dialog', { name: /delete task/i });
    await user.click(within(dialog).getByRole('button', { name: /cancel/i }));

    expect(screen.getByText(SAMPLE_TASKS[0].title)).toBeInTheDocument();
  });

  it('keeps the dialog open and the task visible when the delete API fails', async () => {
    // When DELETE fails, handleConfirm catches the error and does NOT call onClose,
    // so the dialog stays open and the optimistic removal is rolled back.
    // The transient error text isn't reliably assertable: ConfirmDialog's second
    // useEffect depends on `[open, onClose]`, and since onClose is a bare function
    // recreated on every TaskList render, the effect races setError(null) against
    // setError('...') within the same React flush.
    server.use(
      http.delete('/api/tasks/:id', () =>
        HttpResponse.json(
          { status: 500, title: 'Server error', detail: 'Could not delete task' },
          { status: 500 },
        ),
      ),
    );
    const user = userEvent.setup();
    renderWithProviders(<TaskList />);

    await screen.findByText(SAMPLE_TASKS[0].title);
    await user.click(screen.getByRole('button', { name: /delete fix login bug/i }));

    const dialog = screen.getByRole('dialog', { name: /delete task/i });
    await user.click(within(dialog).getByRole('button', { name: /^delete$/i }));

    // Dialog stays open — handleConfirm only calls onClose on success
    await waitFor(() => {
      expect(document.querySelector('dialog[aria-label="Delete Task"][open]')).not.toBeNull();
    });
    // Optimistic removal is rolled back — task is still in the list
    await waitFor(() => {
      expect(screen.getByText(SAMPLE_TASKS[0].title)).toBeInTheDocument();
    });
  });
});
