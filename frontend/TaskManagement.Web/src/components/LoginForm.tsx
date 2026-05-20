import { useState } from 'react';
import { authApi } from '@api/authApi';
import { isApiError } from '@api/error';
import { loginRequestSchema, registerRequestSchema } from '@schemas/auth';
import styles from './LoginForm.module.css';

interface LoginFormProps {
  onSuccess: (token: string) => void;
}

export function LoginForm({ onSuccess }: LoginFormProps) {
  const [mode, setMode] = useState<'login' | 'register'>('login');
  const [email, setEmail] = useState('');
  const [displayName, setDisplayName] = useState('');
  const [password, setPassword] = useState('');
  const [fieldErrors, setFieldErrors] = useState<Record<string, string>>({});
  const [apiError, setApiError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  const toFieldErrors = (issues: Array<{ path: PropertyKey[]; message: string }>) => {
    const errs: Record<string, string> = {};
    for (const { path, message } of issues) {
      const key = String(path[0]);
      if (!errs[key]) errs[key] = message;
    }
    return errs;
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setFieldErrors({});
    setApiError(null);
    setIsSubmitting(true);
    try {
      if (mode === 'login') {
        const parsed = loginRequestSchema.safeParse({ email, password });
        if (!parsed.success) { setFieldErrors(toFieldErrors(parsed.error.issues)); return; }
        const result = await authApi.login(parsed.data);
        onSuccess(result.token);
      } else {
        const parsed = registerRequestSchema.safeParse({ email, displayName, password });
        if (!parsed.success) { setFieldErrors(toFieldErrors(parsed.error.issues)); return; }
        const result = await authApi.register(parsed.data);
        onSuccess(result.token);
      }
    } catch (err) {
      setApiError(isApiError(err) ? err.detail || err.title : 'An unexpected error occurred.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const switchMode = () => {
    setMode(m => (m === 'login' ? 'register' : 'login'));
    setFieldErrors({});
    setApiError(null);
  };

  return (
    <div className={styles.container}>
      <h2>{mode === 'login' ? 'Sign in' : 'Create account'}</h2>

      {apiError && (
        <p className={styles.apiError} role="alert">
          {apiError}
        </p>
      )}

      <form onSubmit={handleSubmit} noValidate className={styles.form}>
        <div className={styles.field}>
          <label htmlFor="email">Email</label>
          <input
            id="email"
            type="email"
            value={email}
            onChange={e => setEmail(e.target.value)}
            autoComplete="email"
            aria-invalid={!!fieldErrors.email}
            aria-describedby={fieldErrors.email ? 'email-error' : undefined}
          />
          {fieldErrors.email && (
            <span id="email-error" className={styles.fieldError}>
              {fieldErrors.email}
            </span>
          )}
        </div>

        {mode === 'register' && (
          <div className={styles.field}>
            <label htmlFor="displayName">Display name</label>
            <input
              id="displayName"
              type="text"
              value={displayName}
              onChange={e => setDisplayName(e.target.value)}
              aria-invalid={!!fieldErrors.displayName}
              aria-describedby={fieldErrors.displayName ? 'displayName-error' : undefined}
            />
            {fieldErrors.displayName && (
              <span id="displayName-error" className={styles.fieldError}>
                {fieldErrors.displayName}
              </span>
            )}
          </div>
        )}

        <div className={styles.field}>
          <label htmlFor="password">Password</label>
          <input
            id="password"
            type="password"
            value={password}
            onChange={e => setPassword(e.target.value)}
            autoComplete={mode === 'login' ? 'current-password' : 'new-password'}
            aria-invalid={!!fieldErrors.password}
            aria-describedby={fieldErrors.password ? 'password-error' : undefined}
          />
          {fieldErrors.password && (
            <span id="password-error" className={styles.fieldError}>
              {fieldErrors.password}
            </span>
          )}
        </div>

        <button type="submit" disabled={isSubmitting} className={styles.submitBtn}>
          {isSubmitting ? 'Please wait…' : mode === 'login' ? 'Sign in' : 'Create account'}
        </button>
      </form>

      <button type="button" className={styles.toggle} onClick={switchMode}>
        {mode === 'login' ? 'No account? Register' : 'Have an account? Sign in'}
      </button>
    </div>
  );
}
