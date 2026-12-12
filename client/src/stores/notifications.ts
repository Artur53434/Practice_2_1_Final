import { defineStore } from 'pinia';
import { ref } from 'vue';
import type { ApiError } from '@/api/http';

/** Уведомление, отображаемое в общем хосте тостов. */
export interface AppNotification {
  id: number;
  kind: 'success' | 'error';
  message: string;
}

const DEFAULT_TIMEOUT_MS = 5000;
const ERROR_TIMEOUT_MS = 8000;

/** Счётчик идентификаторов: модульный, чтобы не зависеть от Math.random. */
let nextId = 1;

/**
 * Единая точка показа уведомлений: успехи и ошибки API.
 * Состояние живёт в Pinia, чтобы любой экран мог сообщить о результате, не зная о разметке.
 */
export const useNotificationsStore = defineStore('notifications', () => {
  const notifications = ref<AppNotification[]>([]);

  /** Убирает уведомление по идентификатору. */
  function dismiss(id: number): void {
    notifications.value = notifications.value.filter((notification) => notification.id !== id);
  }

  /** Добавляет уведомление и планирует авто-скрытие; возвращает его идентификатор. */
  function push(kind: AppNotification['kind'], message: string, timeoutMs: number = DEFAULT_TIMEOUT_MS): number {
    const id = nextId;
    nextId += 1;

    notifications.value = [...notifications.value, { id, kind, message }];

    if (timeoutMs > 0) {
      window.setTimeout(() => dismiss(id), timeoutMs);
    }

    return id;
  }

  /** Показывает нормализованную ошибку API: сначала detail, затем title как запасной вариант. */
  function pushApiError(error: ApiError): void {
    const message = error.detail.trim().length > 0 ? error.detail : error.title;
    push('error', message, ERROR_TIMEOUT_MS);
  }

  /** Очищает все уведомления. */
  function clear(): void {
    notifications.value = [];
  }

  return { notifications, push, pushApiError, dismiss, clear };
});
