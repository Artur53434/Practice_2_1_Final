/**
 * Зеркало DTO из Finance.Application.
 *
 * ВАЖНО: идентификаторы на сервере — Guid, поэтому в JSON они приходят строками
 * ("f905e550-c83c-454e-b028-e582d272aaa7"), а не числами. Суммы — decimal, то есть
 * числа; даты — строки 'yyyy-MM-dd'; перечисления сериализуются строками.
 */

/** Стикер дня, рассчитанный на сервере по сумме трат. */
export type DaySticker = 'Green' | 'Yellow' | 'Red';

/** Категория расходов (GET /api/categories). */
export interface Category {
  id: string;
  name: string;
  monthlyBudget: number;
  isActive: boolean;
}

/** Тело запроса на создание категории. */
export interface CreateCategoryRequest {
  name: string;
  monthlyBudget: number;
  isActive: boolean;
}

/** Тело запроса на изменение категории (полная замена изменяемых полей). */
export type UpdateCategoryRequest = CreateCategoryRequest;

/** Статья расходов (GET /api/expense-items). */
export interface ExpenseItem {
  id: string;
  name: string;
  categoryId: string;
  categoryName: string;
  isActive: boolean;
}

/** Тело запроса на создание и изменение статьи расходов. */
export interface ExpenseItemRequest {
  name: string;
  categoryId: string;
  isActive: boolean;
}

/** Транзакция расхода (GET /api/transactions). */
export interface Transaction {
  id: string;
  /** Дата без времени в формате 'yyyy-MM-dd'. */
  date: string;
  amount: number;
  comment: string | null;
  expenseItemId: string;
  expenseItemName: string;
  categoryId: string;
  categoryName: string;
}

/** Тело запроса на создание и изменение транзакции. */
export interface TransactionRequest {
  /** Дата в формате 'yyyy-MM-dd' — строка, чтобы не терять день при сдвиге часового пояса. */
  date: string;
  amount: number;
  comment?: string | null;
  expenseItemId: string;
}

/** Постраничный конверт ответа GET /api/transactions. */
export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
}

/** Итог дня со стикером (GET /api/analytics/daily). */
export interface DailyAnalytics {
  date: string;
  totalAmount: number;
  sticker: DaySticker;
}

/** Строка отчёта по категории (GET /api/analytics/monthly). */
export interface CategoryBudget {
  categoryId: string;
  categoryName: string;
  monthlyBudget: number;
  actualTotal: number;
  isActive: boolean;
  remaining: number;
}

/** Итоги месяца по категориям и бюджету (GET /api/analytics/monthly). */
export interface MonthlyAnalytics {
  month: string;
  totalBudget: number;
  totalActual: number;
  categories: CategoryBudget[];
}

/** Траты по одной категории (GET /api/analytics/by-category). */
export interface CategoryAmount {
  categoryId: string;
  categoryName: string;
  amount: number;
}

/** Разбивка трат одного дня по категориям (GET /api/analytics/by-category). */
export interface CategoryBreakdown {
  /** День в формате 'yyyy-MM-dd'. */
  date: string;
  totalAmount: number;
  /** Только категории с тратами, по убыванию суммы. */
  categories: CategoryAmount[];
}

/** Траты за один день внутри ряда месяца (GET /api/analytics/daily-series). */
export interface DayAmount {
  /** День в формате 'yyyy-MM-dd'. */
  date: string;
  amount: number;
  sticker: DaySticker;
}

/** Ряд трат по всем дням месяца (GET /api/analytics/daily-series). */
export interface DailySeries {
  /** Месяц в формате 'yyyy-MM'. */
  month: string;
  totalAmount: number;
  /** По одной записи на каждый календарный день месяца, включая дни без трат. */
  days: DayAmount[];
}
