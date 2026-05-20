interface ApiErrorBody {
  status: number;
  title: string;
  detail: string;
  traceId?: string;
}

export class ApiError extends Error {
  readonly status: number;
  readonly title: string;
  readonly detail: string;
  readonly traceId?: string;

  constructor(body: ApiErrorBody) {
    super(body.detail);
    this.name = 'ApiError';
    this.status = body.status;
    this.title = body.title;
    this.detail = body.detail;
    this.traceId = body.traceId;
  }
}

export function isApiError(error: unknown): error is ApiError {
  return error instanceof ApiError;
}
