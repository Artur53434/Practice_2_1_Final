import { http } from '@/api/http';
import type { PagedResult, Transaction, TransactionRequest } from '@/types/models';

/** Параметры списка транзакций; date и month взаимоисключающие. */
export interface TransactionListParams {
  /** Конкретный день, 'yyyy-MM-dd'. */
  date?: string;
  /** Месяц, 'yyyy-MM'. */
  month?: string;
  /** Номер страницы, начиная с 1. */
  page?: number;
  /** Размер страницы, 1..100 (по умолчанию на сервере 20). */
  pageSize?: number;
}

/** Тонкая типизированная обёртка над /api/transactions. Все методы отклоняются с ApiError. */
export const transactionsApi = {
  /**
   * GET /api/transactions — страница транзакций за всё время, за день или за месяц.
   * Сервер отвечает 400, если передать date и month одновременно, поэтому month
   * отбрасывается, как только задан date.
   */
  async list(params: TransactionListParams = {}): Promise<PagedResult<Transaction>> {
    if (params.date && params.month) {
      console.warn('transactionsApi.list: date и month взаимоисключающие, month проигнорирован.');
    }

    const { data } = await http.get<PagedResult<Transaction>>('/api/transactions', {
      params: {
        date: params.date,
        month: params.date ? undefined : params.month,
        page: params.page,
        pageSize: params.pageSize,
      },
    });

    return data;
  },

  /** GET /api/transactions/{id}. */
  async getById(id: string): Promise<Transaction> {
    const { data } = await http.get<Transaction>(`/api/transactions/${id}`);

    return data;
  },

  /** POST /api/transactions — 201; 409 при неактивной статье или превышении дневного лимита. */
  async create(request: TransactionRequest): Promise<Transaction> {
    const { data } = await http.post<Transaction>('/api/transactions', request);

    return data;
  },

  /** PUT /api/transactions/{id} — 409, если статья стала неактивной и её пытаются сменить. */
  async update(id: string, request: TransactionRequest): Promise<Transaction> {
    const { data } = await http.put<Transaction>(`/api/transactions/${id}`, request);

    return data;
  },

  /** DELETE /api/transactions/{id} — 204 No Content. */
  async remove(id: string): Promise<void> {
    await http.delete(`/api/transactions/${id}`);
  },
};
