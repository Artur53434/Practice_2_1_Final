import { http } from '@/api/http';
import type { Category, CreateCategoryRequest, UpdateCategoryRequest } from '@/types/models';

/** Параметры списка категорий. */
export interface CategoryListParams {
  includeInactive?: boolean;
}

/** Тонкая типизированная обёртка над /api/categories. Все методы отклоняются с ApiError. */
export const categoriesApi = {
  /** GET /api/categories — список категорий, отсортированный сервером по названию. */
  async list(params: CategoryListParams = {}): Promise<Category[]> {
    const { data } = await http.get<Category[]>('/api/categories', {
      params: { includeInactive: params.includeInactive },
    });

    return data;
  },

  /** GET /api/categories/{id}. */
  async getById(id: string): Promise<Category> {
    const { data } = await http.get<Category>(`/api/categories/${id}`);

    return data;
  },

  /** POST /api/categories — 201 Created. */
  async create(request: CreateCategoryRequest): Promise<Category> {
    const { data } = await http.post<Category>('/api/categories', request);

    return data;
  },

  /** PUT /api/categories/{id} — полная замена изменяемых полей. */
  async update(id: string, request: UpdateCategoryRequest): Promise<Category> {
    const { data } = await http.put<Category>(`/api/categories/${id}`, request);

    return data;
  },

  /** DELETE /api/categories/{id} — 204 No Content; 409, если у категории есть статьи. */
  async remove(id: string): Promise<void> {
    await http.delete(`/api/categories/${id}`);
  },
};
