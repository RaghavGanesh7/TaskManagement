import path from 'node:path';
import { defineConfig, loadEnv } from 'vite';
import react from '@vitejs/plugin-react';

export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, process.cwd(), '');

  return {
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
          target: env['BACKEND_URL'] ?? 'http://localhost:5296',
          changeOrigin: true,
          secure: false,
        },
      },
    },
  };
});
