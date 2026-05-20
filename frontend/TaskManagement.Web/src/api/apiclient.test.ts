import { afterEach, describe, expect, it } from 'vitest';
import { http, HttpResponse } from 'msw';
import { request } from './apiclient';
import { clearToken, getToken, setToken } from '../auth/authStore';
import { userResponseSchema } from '@schemas/auth';
import { server, SAMPLE_USER } from '../test/handlers';

afterEach(() => {
  clearToken();
});

// ── Authorization header ───────────────────────────────────────────────────────

describe('Authorization header', () => {
  it('sends Bearer token when one is stored', async () => {
    setToken('test-jwt');
    let captured: string | null = null;

    server.use(
      http.get('/api/auth/me', ({ request: req }) => {
        captured = req.headers.get('Authorization');
        return HttpResponse.json(SAMPLE_USER);
      }),
    );

    await request('/auth/me', userResponseSchema);
    expect(captured).toBe('Bearer test-jwt');
  });

  it('omits Authorization header when no token is stored', async () => {
    let captured: string | null = 'initial';

    server.use(
      http.get('/api/auth/me', ({ request: req }) => {
        captured = req.headers.get('Authorization');
        return HttpResponse.json(SAMPLE_USER);
      }),
    );

    await request('/auth/me', userResponseSchema);
    expect(captured).toBeNull();
  });
});

// ── 401 handling ───────────────────────────────────────────────────────────────

describe('401 response', () => {
  it('clears token and dispatches auth:unauthorized on 401', async () => {
    setToken('valid-jwt');
    let eventFired = false;
    const listener = () => {
      eventFired = true;
    };
    window.addEventListener('auth:unauthorized', listener);

    server.use(
      http.get('/api/auth/me', () =>
        HttpResponse.json({ status: 401, title: 'Unauthorized', detail: '' }, { status: 401 }),
      ),
    );

    try {
      await expect(request('/auth/me', userResponseSchema)).rejects.toThrow();
    } finally {
      window.removeEventListener('auth:unauthorized', listener);
    }

    expect(getToken()).toBeNull();
    expect(eventFired).toBe(true);
  });
});
