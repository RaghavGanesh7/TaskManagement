import { z } from 'zod';

export const registerRequestSchema = z.object({
  email:       z.string().trim().min(1, 'Email is required').email('Invalid email address'),
  displayName: z.string().trim().min(1, 'Display name is required').max(100),
  password:    z.string().min(1, 'Password is required'),
});

export const loginRequestSchema = z.object({
  email:    z.string().trim().min(1, 'Email is required').email('Invalid email address'),
  password: z.string().min(1, 'Password is required'),
});

export const authResponseSchema = z.object({
  token:       z.string(),
  email:       z.string(),
  displayName: z.string(),
  expiresAt:   z.string().datetime({ offset: true }),
});

export const userResponseSchema = z.object({
  id:          z.number().int().positive(),
  email:       z.string(),
  displayName: z.string(),
  createdDate: z.string().datetime({ offset: true }),
  isActive:    z.boolean(),
});

export type RegisterRequest = z.infer<typeof registerRequestSchema>;
export type LoginRequest    = z.infer<typeof loginRequestSchema>;
export type AuthResponse    = z.infer<typeof authResponseSchema>;
export type UserResponse    = z.infer<typeof userResponseSchema>;
