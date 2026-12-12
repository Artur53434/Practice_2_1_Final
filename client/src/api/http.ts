import axios, { type AxiosInstance } from 'axios';

/**
 * Нормализованная ошибка API. Любой сбой запроса превращается в этот объект,
 * поэтому экраны знают только два пути отображения: fieldErrors и detail.
 */
export interface ApiError {
  /** HTTP-статус; 0 — сетевой сбой, таймаут или иная нештатная ситуация. */
  status: number;
  /** Короткий заголовок ('Ошибка валидации запроса', 'Конфликт', 'Сеть недоступна'). */
  title: string;
  /** Понятное пользователю описание; текст сервера передаётся без изменений. */
  detail: string;
  /** Имя поля -> сообщения, взятые из ValidationProblemDetails.errors. */
  fieldErrors: Record<string, string[]>;
}

/** Формат RFC 7807, который возвращает API (поля необязательные — читаем защищённо). */
interface ProblemDetailsPayload {
  title?: string;
  detail?: string;
  status?: number;
  errors?: Record<string, string[]>;
}

const baseUrl = import.meta.env.VITE_API_BASE_URL;

/**
 * Единственный экземпляр axios для всего приложения.
 * Учётных данных нет, поэтому withCredentials не включаем: CORS настроен на сервере.
 */
export const http: AxiosInstance = axios.create({
  baseURL: baseUrl,
  timeout: 15000,
  headers: { 'Content-Type': 'application/json' },
});

/** Проверяет, что значение уже является нормализованной ошибкой API. */
export function isApiError(value: unknown): value is ApiError {
  if (typeof value !== 'object' || value === null) {
    return false;
  }

  const candidate = value as Partial<ApiError>;

  return (
    typeof candidate.status === 'number' &&
    typeof candidate.title === 'string' &&
    typeof candidate.detail === 'string' &&
    typeof candidate.fieldErrors === 'object' &&
    candidate.fieldErrors !== null
  );
}

/**
 * Приводит любое исключение к ApiError. Никогда не выбрасывает сам,
 * чтобы обработчик ошибки не мог сломать обработку ошибки.
 */
export function normalizeApiError(error: unknown): ApiError {
  if (axios.isAxiosError(error)) {
    const response = error.response;

    if (response) {
      const payload = (response.data ?? {}) as ProblemDetailsPayload;
      const status = response.status;
      const fieldErrors = payload.errors ?? {};
      const hasFieldErrors = Object.keys(fieldErrors).length > 0;

      return {
        status,
        title: payload.title ?? fallbackTitle(status),
        detail: payload.detail ?? (hasFieldErrors ? 'Проверьте правильность заполнения полей.' : fallbackDetail(status)),
        fieldErrors,
      };
    }

    if (error.code === 'ECONNABORTED') {
      return {
        status: 0,
        title: 'Превышено время ожидания',
        detail: 'Сервер не ответил вовремя. Проверьте, что API запущен, и повторите попытку.',
        fieldErrors: {},
      };
    }

    return {
      status: 0,
      title: 'Сеть недоступна',
      detail: `Не удалось связаться с сервером. Проверьте, что API запущен по адресу ${baseUrl}.`,
      fieldErrors: {},
    };
  }

  if (isApiError(error)) {
    return error;
  }

  return {
    status: 0,
    title: 'Непредвиденная ошибка',
    detail: error instanceof Error ? error.message : String(error),
    fieldErrors: {},
  };
}

/** Заголовок по статусу, если сервер не прислал title. */
function fallbackTitle(status: number): string {
  if (status === 400) {
    return 'Ошибка валидации запроса';
  }

  if (status === 404) {
    return 'Запись не найдена';
  }

  if (status === 409) {
    return 'Конфликт';
  }

  if (status >= 500) {
    return 'Ошибка сервера';
  }

  return 'Ошибка запроса';
}

/** Описание по статусу, если сервер не прислал detail. */
function fallbackDetail(status: number): string {
  if (status === 404) {
    return 'Запрошенная запись не существует или была удалена.';
  }

  if (status === 409) {
    return 'Действие нарушает бизнес-правила: операция отклонена.';
  }

  if (status >= 500) {
    return 'Сервер не смог обработать запрос. Повторите попытку позже.';
  }

  return 'Запрос не удалось выполнить.';
}

http.interceptors.response.use(
  (response) => response,
  (error: unknown) => Promise.reject(normalizeApiError(error)),
);
