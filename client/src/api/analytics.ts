import { http } from '@/api/http';
import type {
  CategoryBreakdown,
  DailyAnalytics,
  DailySeries,
  MonthlyAnalytics,
} from '@/types/models';

/** Тонкая типизированная обёртка над /api/analytics. Все методы отклоняются с ApiError. */
export const analyticsApi = {
  /** GET /api/analytics/daily — сумма трат за день и стикер. */
  async daily(date: string): Promise<DailyAnalytics> {
    const { data } = await http.get<DailyAnalytics>('/api/analytics/daily', { params: { date } });

    return data;
  },

  /** GET /api/analytics/monthly — итоги месяца по категориям и бюджеты. */
  async monthly(month: string): Promise<MonthlyAnalytics> {
    const { data } = await http.get<MonthlyAnalytics>('/api/analytics/monthly', { params: { month } });

    return data;
  },

  /** GET /api/analytics/by-category — разбивка трат дня по категориям. */
  async byCategory(date: string): Promise<CategoryBreakdown> {
    const { data } = await http.get<CategoryBreakdown>('/api/analytics/by-category', { params: { date } });

    return data;
  },

  /** GET /api/analytics/daily-series — траты по всем дням месяца. */
  async dailySeries(month: string): Promise<DailySeries> {
    const { data } = await http.get<DailySeries>('/api/analytics/daily-series', { params: { month } });

    return data;
  },
};
