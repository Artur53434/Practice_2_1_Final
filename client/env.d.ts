/// <reference types="vite/client" />

/**
 * Переменные окружения клиента, читаемые через import.meta.env.
 * Явная типизация превращает опечатку в имени переменной в ошибку компиляции.
 */
interface ImportMetaEnv {
  /** Базовый адрес ASP.NET Core API, например http://127.0.0.1:63815. */
  readonly VITE_API_BASE_URL: string;
}

interface ImportMeta {
  readonly env: ImportMetaEnv;
}

declare module '*.vue' {
  import type { DefineComponent } from 'vue';

  const component: DefineComponent<Record<string, unknown>, Record<string, unknown>, unknown>;
  export default component;
}
