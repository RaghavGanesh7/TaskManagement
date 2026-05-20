import path from 'node:path';
import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

export default defineConfig({
  plugins: [react()],
  resolve: {
    alias: {
      '@schemas': path.resolve(__dirname, './src/schemas'),
      '@api': path.resolve(__dirname, './src/api'),
    },
  },
  server: {
    proxy: {
      '/api': {
        target: process.env['BACKEND_URL'] ?? 'https://localhost:7248',
        changeOrigin: true,
        secure: false,
      },
    },
  },
});
