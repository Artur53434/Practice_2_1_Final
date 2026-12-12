import { defineStore } from 'pinia';
import { computed, ref } from 'vue';
import { isApiError, normalizeApiError, type ApiError } from '@/api/http';
import { transactionsApi, type TransactionListParams } from '@/api/transactions';
import { useAnalyticsStore } from '@/stores/analytics';
import type { Transaction, TransactionRequest } from '@/types/models';
import { thisApiMonth, todayApiDate } from '@/utils/date';

/** Режим фильтрации списка транзакций на стороне сервера. */
export type TransactionFilterMode = 'all' | 'day' | 'month';

/** Размер страницы по умолчанию (совпадает с серверным). */
export const DEFAULT_PAGE_SIZE = 20;
/** Максимальный размер страницы, который принимает сервер. */
export const MAX_PAGE_SIZE = 100;

/**
 * Список транзакций с серверной пагинацией и фильтром периода.
 * date и month взаимоисключающие: одновременно уходит только один из них.
 */
export const useTransactionsStore = defineStore('transactions', () => {
  const analytics = useAnalyticsStore();

  const items = ref<Transaction[]>([]);
  const page = ref(1);
  const pageSize = ref(DEFAULT_PAGE_SIZE);
  const totalCount = ref(0);
  const mode = ref<TransactionFilterMode>('all');
  const date = ref<string>(todayApiDate());
  const month = ref<string>(thisApiMonth());
  const isLoading = ref(false);
  const error = ref<ApiError | null>(null);

  /** Количество страниц, минимум 1 — чтобы панель не показывала «стр. 1 из 0». */
  const totalPages = computed<number>(() => Math.max(1, Math.ceil(totalCount.value / pageSize.value)));

  function toApiError(caught: unknown): ApiError {
    return isApiError(caught) ? caught : normalizeApiError(caught);
  }

  /** Собирает параметры запроса строго с одним фильтром периода. */
  function buildParams(): TransactionListParams {
    const params: TransactionListParams = { page: page.value, pageSize: pageSize.value };

    if (mode.value === 'day') {
      params.date = date.value;
    }

    if (mode.value === 'month') {
      params.month = month.value;
    }

    return params;
  }

  /** Загружает текущую страницу согласно выбранному фильтру. */
  async function fetchPage(): Promise<void> {
    isLoading.value = true;
    error.value = null;

    try {
      const result = await transactionsApi.list(buildParams());

      items.value = result.items;
      totalCount.value = result.totalCount;
      page.value = result.page;
      pageSize.value = result.pageSize;
    } catch (caught) {
      const apiError = toApiError(caught);
      error.value = apiError;
      throw apiError;
    } finally {
      isLoading.value = false;
    }
  }

  /** Переключает режим фильтрации и возвращается на первую страницу. */
  async function setMode(next: TransactionFilterMode): Promise<void> {
    if (mode.value === next) {
      return;
    }

    mode.value = next;
    page.value = 1;
    await fetchPage();
  }

  /** Выбирает конкретный день: 'yyyy-MM-dd'. */
  async function setDate(next: string): Promise<void> {
    date.value = next;
    mode.value = 'day';
    page.value = 1;
    await fetchPage();
  }

  /** Выбирает месяц: 'yyyy-MM'. */
  async function setMonth(next: string): Promise<void> {
    month.value = next;
    mode.value = 'month';
    page.value = 1;
    await fetchPage();
  }

  /** Переходит на страницу в пределах допустимого диапазона. */
  async function setPage(next: number): Promise<void> {
    const clamped = Math.min(Math.max(1, next), totalPages.value);

    if (clamped === page.value) {
      return;
    }

    page.value = clamped;
    await fetchPage();
  }

  /** Меняет размер страницы в пределах 1..MAX_PAGE_SIZE и возвращается на первую страницу. */
  async function setPageSize(next: number): Promise<void> {
    const clamped = Math.min(Math.max(1, next), MAX_PAGE_SIZE);

    if (clamped === pageSize.value) {
      return;
    }

    pageSize.value = clamped;
    page.value = 1;
    await fetchPage();
  }

  /** Создаёт транзакцию, перечитывает страницу и сбрасывает кэш аналитики. */
  async function create(request: TransactionRequest): Promise<Transaction> {
    error.value = null;

    try {
      const created = await transactionsApi.create(request);
      await fetchPage();
      analytics.invalidate();

      return created;
    } catch (caught) {
      const apiError = toApiError(caught);
      error.value = apiError;
      throw apiError;
    }
  }

  /** Изменяет транзакцию, перечитывает страницу и сбрасывает кэш аналитики. */
  async function update(id: string, request: TransactionRequest): Promise<Transaction> {
    error.value = null;

    try {
      const updated = await transactionsApi.update(id, request);
      await fetchPage();
      analytics.invalidate();

      return updated;
    } catch (caught) {
      const apiError = toApiError(caught);
      error.value = apiError;
      throw apiError;
    }
  }

  /**
   * Удаляет транзакцию. Если удалена последняя строка страницы (не первой),
   * сначала переходим на предыдущую страницу, чтобы не остаться на пустой.
   */
  async function remove(id: string): Promise<void> {
    error.value = null;

    try {
      await transactionsApi.remove(id);

      if (items.value.length === 1 && page.value > 1) {
        page.value -= 1;
      }

      await fetchPage();
      analytics.invalidate();
    } catch (caught) {
      const apiError = toApiError(caught);
      error.value = apiError;
      throw apiError;
    }
  }

  /** Берёт транзакцию из кэша страницы либо загружает её с сервера. */
  async function ensureItem(id: string): Promise<Transaction> {
    const cached = items.value.find((transaction) => transaction.id === id);

    if (cached) {
      return cached;
    }

    try {
      return await transactionsApi.getById(id);
    } catch (caught) {
      const apiError = toApiError(caught);
      error.value = apiError;
      throw apiError;
    }
  }

  /** Сбрасывает ошибку, например после закрытия блока ProblemAlert. */
  function clearError(): void {
    error.value = null;
  }

  return {
    items,
    page,
    pageSize,
    totalCount,
    mode,
    date,
    month,
    isLoading,
    error,
    totalPages,
    fetchPage,
    setMode,
    setDate,
    setMonth,
    setPage,
    setPageSize,
    create,
    update,
    remove,
    ensureItem,
    clearError,
  };
});
