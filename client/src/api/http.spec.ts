import { describe, expect, it } from 'vitest';
import { isApiError, normalizeApiError, type ApiError } from '@/api/http';

/**
 * Собирает объект, который axios.isAxiosError принимает за ошибку axios.
 * Ответ и код задаются явно, чтобы проверить все ветки нормализации.
 */
function fakeAxiosError(payload: { status?: number; data?: unknown; code?: string }): unknown {
  return {
    isAxiosError: true,
    code: payload.code,
    response: payload.status === undefined ? undefined : { status: payload.status, data: payload.data },
  };
}

describe('normalizeApiError', () => {
  it('maps ValidationProblemDetails errors into fieldErrors', () => {
    const error = normalizeApiError(
      fakeAxiosError({
        status: 400,
        data: { title: 'Ошибка валидации запроса', errors: { Name: ['Название обязательно.'] } },
      }),
    );

    expect(error.status).toBe(400);
    expect(error.fieldErrors['Name']).toEqual(['Название обязательно.']);
    expect(error.title).toBe('Ошибка валидации запроса');
  });

  it('maps ProblemDetails title and detail for conflict responses', () => {
    const error = normalizeApiError(
      fakeAxiosError({
        status: 409,
        data: { title: 'Конфликт', detail: 'Нельзя удалить категорию, у неё есть статьи расходов.' },
      }),
    );

    expect(error.status).toBe(409);
    expect(error.detail).toBe('Нельзя удалить категорию, у неё есть статьи расходов.');
    expect(error.fieldErrors).toEqual({});
  });

  it('falls back to a readable detail when the server sends no payload', () => {
    const error = normalizeApiError(fakeAxiosError({ status: 409 }));

    expect(error.status).toBe(409);
    expect(error.detail.length).toBeGreaterThan(0);
  });

  it('returns status 0 with a readable message for network failures', () => {
    const error = normalizeApiError(fakeAxiosError({}));

    expect(error.status).toBe(0);
    expect(error.title).toBe('Сеть недоступна');
    expect(error.detail).toContain('API');
  });

  it('reports a timeout with a dedicated message', () => {
    const error = normalizeApiError(fakeAxiosError({ code: 'ECONNABORTED' }));

    expect(error.status).toBe(0);
    expect(error.title).toContain('время');
  });

  it('never throws on arbitrary input', () => {
    expect(() => normalizeApiError('boom')).not.toThrow();
    expect(normalizeApiError('boom').status).toBe(0);
    expect(normalizeApiError(null).status).toBe(0);
  });

  it('passes an already normalized error through unchanged', () => {
    const original: ApiError = { status: 409, title: 'Конфликт', detail: 'Текст', fieldErrors: {} };

    expect(normalizeApiError(original)).toBe(original);
  });
});

describe('isApiError', () => {
  it('accepts a normalized error object', () => {
    expect(isApiError({ status: 400, title: 't', detail: 'd', fieldErrors: {} })).toBe(true);
  });

  it('rejects arbitrary values', () => {
    expect(isApiError(null)).toBe(false);
    expect(isApiError('error')).toBe(false);
    expect(isApiError({ status: 400 })).toBe(false);
  });
});
