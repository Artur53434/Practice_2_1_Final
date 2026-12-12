import { defineStore } from 'pinia';
import { computed, ref } from 'vue';
import { expenseItemsApi } from '@/api/expenseItems';
import { isApiError, normalizeApiError, type ApiError } from '@/api/http';
import type { ExpenseItem, ExpenseItemRequest } from '@/types/models';

/** Активные статьи, сгруппированные по названию категории для <optgroup>. */
export interface ExpenseItemGroup {
  categoryName: string;
  items: ExpenseItem[];
}

/**
 * Справочник статей расходов. Признак активности статьи — единственное,
 * что влияет на возможность выбрать статью при создании транзакции.
 */
export const useExpenseItemsStore = defineStore('expenseItems', () => {
  const items = ref<ExpenseItem[]>([]);
  // Управляющий экран по умолчанию показывает и неактивные статьи:
  // именно там пользователь «замораживает» статью.
  const includeInactive = ref(true);
  const categoryId = ref<string | null>(null);
  const isLoading = ref(false);
  const error = ref<ApiError | null>(null);

  /** Только активные статьи — единственный допустимый источник для выбора в транзакции. */
  const activeItems = computed<ExpenseItem[]>(() => items.value.filter((item) => item.isActive));

  /** Активные статьи, сгруппированные по категории, для выпадающего списка. */
  const activeItemsByCategory = computed<ExpenseItemGroup[]>(() => {
    const groups = new Map<string, ExpenseItemGroup>();

    for (const item of activeItems.value) {
      const existing = groups.get(item.categoryName);

      if (existing) {
        existing.items.push(item);
      } else {
        groups.set(item.categoryName, { categoryName: item.categoryName, items: [item] });
      }
    }

    return [...groups.values()];
  });

  function toApiError(caught: unknown): ApiError {
    return isApiError(caught) ? caught : normalizeApiError(caught);
  }

  /** Загружает статьи, опционально переопределяя фильтр по категории и режим активности. */
  async function fetchAll(options?: { categoryId?: string | null; includeInactive?: boolean }): Promise<void> {
    if (options?.includeInactive !== undefined) {
      includeInactive.value = options.includeInactive;
    }

    if (options?.categoryId !== undefined) {
      categoryId.value = options.categoryId;
    }

    isLoading.value = true;
    error.value = null;

    try {
      items.value = await expenseItemsApi.list({
        categoryId: categoryId.value ?? undefined,
        includeInactive: includeInactive.value,
      });
    } catch (caught) {
      const apiError = toApiError(caught);
      error.value = apiError;
      throw apiError;
    } finally {
      isLoading.value = false;
    }
  }

  /** Создаёт статью и перечитывает список. */
  async function create(request: ExpenseItemRequest): Promise<ExpenseItem> {
    error.value = null;

    try {
      const created = await expenseItemsApi.create(request);
      await fetchAll();

      return created;
    } catch (caught) {
      const apiError = toApiError(caught);
      error.value = apiError;
      throw apiError;
    }
  }

  /** Изменяет статью и перечитывает список. */
  async function update(id: string, request: ExpenseItemRequest): Promise<ExpenseItem> {
    error.value = null;

    try {
      const updated = await expenseItemsApi.update(id, request);
      await fetchAll();

      return updated;
    } catch (caught) {
      const apiError = toApiError(caught);
      error.value = apiError;
      throw apiError;
    }
  }

  /** Удаляет статью; при 409 (есть транзакции) список не меняется, ошибка пробрасывается. */
  async function remove(id: string): Promise<void> {
    error.value = null;

    try {
      await expenseItemsApi.remove(id);
      await fetchAll();
    } catch (caught) {
      const apiError = toApiError(caught);
      error.value = apiError;
      throw apiError;
    }
  }

  /**
   * Возвращает статью из кэша, а при отсутствии — загружает с сервера и кладёт в кэш.
   * Нужно форме редактирования транзакции: там важно знать признак активности статьи.
   */
  async function ensureItem(id: string): Promise<ExpenseItem> {
    const cached = items.value.find((item) => item.id === id);

    if (cached) {
      return cached;
    }

    try {
      const loaded = await expenseItemsApi.getById(id);
      items.value = [...items.value, loaded];

      return loaded;
    } catch (caught) {
      const apiError = toApiError(caught);
      error.value = apiError;
      throw apiError;
    }
  }

  /** Ленивая загрузка справочника целиком. */
  async function ensureLoaded(): Promise<void> {
    if (items.value.length === 0 && !isLoading.value) {
      await fetchAll();
    }
  }

  return {
    items,
    includeInactive,
    categoryId,
    isLoading,
    error,
    activeItems,
    activeItemsByCategory,
    fetchAll,
    create,
    update,
    remove,
    ensureItem,
    ensureLoaded,
  };
});
