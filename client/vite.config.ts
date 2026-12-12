import { fileURLToPath, URL } from 'node:url';
import vue from '@vitejs/plugin-vue';
// defineConfig из vitest/config расширяет конфиг Vite секцией test.
import { defineConfig } from 'vitest/config';

export default defineConfig({
  plugins: [vue()],
  resolve: {
    alias: {
      '@': fileURLToPath(new URL('./src', import.meta.url)),
    },
  },
  // strictPort гарантирует, что origin останется ровно http://localhost:5173 —
  // именно этот адрес указан в Cors:AllowedOrigins на стороне API.
  // Без strictPort Vite молча уйдёт на 5174 и запросы начнут падать по CORS.
  server: {
    port: 5173,
    strictPort: true,
  },
  preview: {
    port: 4173,
    strictPort: true,
  },
  test: {
    environment: 'jsdom',
    globals: true,
    include: ['src/**/*.spec.ts'],
  },
});
