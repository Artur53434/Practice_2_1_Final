import { defineStore } from 'pinia';
import { ref } from 'vue';
import { analyticsApi } from '@/api/analytics';
import { isApiError, normalizeApiError, type ApiError } from '@/api/http';
import type {
  CategoryBreakdown,
  DailyAnalytics,
  DailySeries,
  MonthlyAnalytics,
} from '@/types/models';

/**
 * Кэш агрегатов аналитики: итог дня со стикером, месячный отчёт по бюджетам,
 * разбивка дня по категориям и ряд трат по дням месяца.
 *
 * После мутаций транзакций кэш не перезапрашивается, а сбрасывается (invalidate):
 * экран сам вызовет нужный fetch с force при следующей активации.
 */
export const useAnalyticsStore = defineStore('analytics', () => {
  const daily = ref<DailyAnalytics | null>(null);
  const dailyDate = ref<string | null>(null);
  const monthly = ref<MonthlyAnalytics | null>(null);
  const monthlyMonth = ref<string | null>(null);
  const byCategory = ref<CategoryBreakdown | null>(null);
  const byCategoryDate = ref<string | null>(null);
  const dailySeries = ref<DailySeries | null>(null);
  const dailySeriesMonth = ref<string | null>(null);
  const isLoadingDaily = ref(false);
  const isLoadingMonthly = ref(false);
  const isLoadingByCategory = ref(false);
  const isLoadingDailySeries = ref(false);
  const error = ref<ApiError | null>(null);

  /** Приводит любое исключение к ApiError. */
  function toApiError(caught: unknown): ApiError {
    return isApiError(caught) ? caught : normalizeApiError(caught);
  }

  /**
   * Загружает итог дня и стикер. Повторный запрос пропускается,
   * если кэш уже соответствует запрошенной дате и force не задан.
   */
  async function fetchDaily(date: string, force = false): Promise<void> {
    if (!force && dailyDate.value === date && daily.value !== null) {
      return;
    }

    isLoadingDaily.value = true;
    error.value = null;

    try {
      daily.value = await analyticsApi.daily(date);
      dailyDate.value = date;
    } catch (caught) {
      const apiError = toApiError(caught);
      error.value = apiError;
      throw apiError;
    } finally {
      isLoadingDaily.value = false;
    }
  }

  /**
   * Загружает месячный отчёт «бюджет против факта».
   * Повторный запрос пропускается при совпадении кэша и отсутствии force.
   */
  async function fetchMonthly(month: string, force = false): Promise<void> {
    if (!force && monthlyMonth.value === month && monthly.value !== null) {
      return;
    }

    isLoadingMonthly.value = true;
    error.value = null;

    try {
      monthly.value = await analyticsApi.monthly(month);
      monthlyMonth.value = month;
    } catch (caught) {
      const apiError = toApiError(caught);
      error.value = apiError;
      throw apiError;
    } finally {
      isLoadingMonthly.value = false;
    }
  }

  /**
   * Загружает разбивку трат дня по категориям.
   * Повторный запрос пропускается при совпадении кэша и отсутствии force.
   */
  async function fetchByCategory(date: string, force = false): Promise<void> {
    if (!force && byCategoryDate.value === date && byCategory.value !== null) {
      return;
    }

    isLoadingByCategory.value = true;
    error.value = null;

    try {
      byCategory.value = await analyticsApi.byCategory(date);
      byCategoryDate.value = date;
    } catch (caught) {
      const apiError = toApiError(caught);
      error.value = apiError;
      throw apiError;
    } finally {
      isLoadingByCategory.value = false;
    }
  }

  /**
   * Загружает ряд трат по дням месяца.
   * Повторный запрос пропускается при совпадении кэша и отсутствии force.
   */
  async function fetchDailySeries(month: string, force = false): Promise<void> {
    if (!force && dailySeriesMonth.value === month && dailySeries.value !== null) {
      return;
    }

    isLoadingDailySeries.value = true;
    error.value = null;

    try {
      dailySeries.value = await analyticsApi.dailySeries(month);
      dailySeriesMonth.value = month;
    } catch (caught) {
      const apiError = toApiError(caught);
      error.value = apiError;
      throw apiError;
    } finally {
      isLoadingDailySeries.value = false;
    }
  }

  /** Сбрасывает кэш итога дня и разбивки по категориям того же дня. */
  function invalidateDaily(): void {
    daily.value = null;
    dailyDate.value = null;
    byCategory.value = null;
    byCategoryDate.value = null;
  }

  /** Сбрасывает кэш месячного отчёта и ряда по дням того же месяца. */
  function invalidateMonthly(): void {
    monthly.value = null;
    monthlyMonth.value = null;
    dailySeries.value = null;
    dailySeriesMonth.value = null;
  }

  /** Сбрасывает все агрегаты: вызывается после любой мутации транзакций. */
  function invalidate(): void {
    invalidateDaily();
    invalidateMonthly();
  }

  return {
    daily,
    dailyDate,
    monthly,
    monthlyMonth,
    byCategory,
    byCategoryDate,
    dailySeries,
    dailySeriesMonth,
    isLoadingDaily,
    isLoadingMonthly,
    isLoadingByCategory,
    isLoadingDailySeries,
    error,
    fetchDaily,
    fetchMonthly,
    fetchByCategory,
    fetchDailySeries,
    invalidate,
    invalidateDaily,
    invalidateMonthly,
    toApiError,
  };
});
