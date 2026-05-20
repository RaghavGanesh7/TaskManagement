import {
  authResponseSchema,
  userResponseSchema,
  type AuthResponse,
  type LoginRequest,
  type RegisterRequest,
  type UserResponse,
} from '@schemas/auth';
import { request } from './apiclient';

export const authApi = {
  register(data: RegisterRequest): Promise<AuthResponse> {
    return request('/auth/register', authResponseSchema, {
      method: 'POST',
      body: JSON.stringify(data),
    });
  },

  login(data: LoginRequest): Promise<AuthResponse> {
    return request('/auth/login', authResponseSchema, {
      method: 'POST',
      body: JSON.stringify(data),
    });
  },

  me(): Promise<UserResponse> {
    return request('/auth/me', userResponseSchema);
  },
};
