import { defineStore } from 'pinia';
import { computed, ref } from 'vue';
import { categoriesApi } from '@/api/categories';
import { isApiError, normalizeApiError, type ApiError } from '@/api/http';
import type { Category, CreateCategoryRequest, UpdateCategoryRequest } from '@/types/models';

/**
 * Справочник категорий расходов: единственный источник данных для таблицы категорий
 * и для выпадающих списков на других экранах.
 */
export const useCategoriesStore = defineStore('categories', () => {
  const items = ref<Category[]>([]);
  const includeInactive = ref(false);
  const isLoading = ref(false);
  const error = ref<ApiError | null>(null);

  /** Только активные категории — используются в выборе категории статьи расхода. */
  const activeItems = computed<Category[]>(() => items.value.filter((category) => category.isActive));

  /** Приводит любое исключение к ApiError, не полагаясь на форму брошенного значения. */
  function toApiError(caught: unknown): ApiError {
    return isApiError(caught) ? caught : normalizeApiError(caught);
  }

  /** Загружает список категорий; аргумент позволяет экрану принудительно задать режим. */
  async function fetchAll(includeInactiveOverride?: boolean): Promise<void> {
    if (includeInactiveOverride !== undefined) {
      includeInactive.value = includeInactiveOverride;
    }

    isLoading.value = true;
    error.value = null;

    try {
      items.value = await categoriesApi.list({ includeInactive: includeInactive.value });
    } catch (caught) {
      const apiError = toApiError(caught);
      error.value = apiError;
      throw apiError;
    } finally {
      isLoading.value = false;
    }
  }

  /** Создаёт категорию и перечитывает список: сервер остаётся источником истины. */
  async function create(request: CreateCategoryRequest): Promise<Category> {
    error.value = null;

    try {
      const created = await categoriesApi.create(request);
      await fetchAll();

      return created;
    } catch (caught) {
      const apiError = toApiError(caught);
      error.value = apiError;
      throw apiError;
    }
  }

  /** Изменяет категорию и перечитывает список. */
  async function update(id: string, request: UpdateCategoryRequest): Promise<Category> {
    error.value = null;

    try {
      const updated = await categoriesApi.update(id, request);
      await fetchAll();

      return updated;
    } catch (caught) {
      const apiError = toApiError(caught);
      error.value = apiError;
      throw apiError;
    }
  }

  /**
   * Удаляет категорию. При 409 (у категории есть статьи) список не меняется,
   * а ошибка пробрасывается, чтобы экран показал её пользователю.
   */
  async function remove(id: string): Promise<void> {
    error.value = null;

    try {
      await categoriesApi.remove(id);
      await fetchAll();
    } catch (caught) {
      const apiError = toApiError(caught);
      error.value = apiError;
      throw apiError;
    }
  }

  /** Ленивая загрузка: используется экранами, которым нужен только справочник. */
  async function ensureLoaded(): Promise<void> {
    if (items.value.length === 0 && !isLoading.value) {
      await fetchAll();
    }
  }

  return {
    items,
    includeInactive,
    isLoading,
    error,
    activeItems,
    fetchAll,
    create,
    update,
    remove,
    ensureLoaded,
  };
});
