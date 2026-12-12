import { http } from '@/api/http';
import type { ExpenseItem, ExpenseItemRequest } from '@/types/models';

/** Параметры списка статей расходов. */
export interface ExpenseItemListParams {
  categoryId?: string;
  includeInactive?: boolean;
}

/** Тонкая типизированная обёртка над /api/expense-items. Все методы отклоняются с ApiError. */
export const expenseItemsApi = {
  /** GET /api/expense-items — статьи расходов с названием категории. */
  async list(params: ExpenseItemListParams = {}): Promise<ExpenseItem[]> {
    const { data } = await http.get<ExpenseItem[]>('/api/expense-items', {
      params: { categoryId: params.categoryId, includeInactive: params.includeInactive },
    });

    return data;
  },

  /** GET /api/expense-items/{id}. */
  async getById(id: string): Promise<ExpenseItem> {
    const { data } = await http.get<ExpenseItem>(`/api/expense-items/${id}`);

    return data;
  },

  /** POST /api/expense-items — 201 Created. */
  async create(request: ExpenseItemRequest): Promise<ExpenseItem> {
    const { data } = await http.post<ExpenseItem>('/api/expense-items', request);

    return data;
  },

  /** PUT /api/expense-items/{id}. */
  async update(id: string, request: ExpenseItemRequest): Promise<ExpenseItem> {
    const { data } = await http.put<ExpenseItem>(`/api/expense-items/${id}`, request);

    return data;
  },

  /** DELETE /api/expense-items/{id} — 204; 409, если по статье есть транзакции. */
  async remove(id: string): Promise<void> {
    await http.delete(`/api/expense-items/${id}`);
  },
};
