import type { CategoryAmount, DayAmount, DaySticker } from '@/types/models';

/** Отступы внутри области графика, в единицах viewBox. */
export interface ChartPadding {
  top: number;
  right: number;
  bottom: number;
  left: number;
}

/** Геометрия одного столбца в SVG-графике по дням. */
export interface BarLayout {
  date: string;
  amount: number;
  sticker: DaySticker;
  x: number;
  y: number;
  width: number;
  height: number;
  centerX: number;
}

/** Строка горизонтальной диаграммы по категориям. */
export interface CategoryRow {
  categoryId: string;
  categoryName: string;
  amount: number;
  /** Доля в общем итоге дня, 0..100. */
  percent: number;
  /** Ширина полосы относительно самой крупной категории, 0..100. */
  barPercent: number;
}

/** Минимальный верхний предел оси: при нулевых тратах график не должен схлопываться. */
export const MIN_AXIS_MAX = 100;

/** Доля полосы столбца, отводимая на промежуток между столбцами. */
const BAR_GAP_RATIO = 0.25;

/** Мантиссы «круглых» значений, используемые для верхнего предела оси. */
const NICE_STEPS = [1, 2, 5, 10] as const;

/**
 * Округляет значение вверх до «читаемого» предела оси (1/2/5 × 10^n).
 * Для нуля и отрицательных значений возвращает {@link MIN_AXIS_MAX}.
 */
export function niceMax(value: number): number {
  if (!Number.isFinite(value) || value <= 0) {
    return MIN_AXIS_MAX;
  }

  const exponent = Math.floor(Math.log10(value));
  const magnitude = 10 ** exponent;
  const normalized = value / magnitude;
  const step = NICE_STEPS.find((candidate) => normalized <= candidate) ?? 10;

  return step * magnitude;
}

/** Возвращает `count + 1` равномерно распределённых отметки оси от 0 до `max`. */
export function yAxisTicks(max: number, count: number): number[] {
  if (!Number.isFinite(max) || max <= 0 || count <= 0) {
    return [0];
  }

  return Array.from({ length: count + 1 }, (_, index) => (max / count) * index);
}

/** Раскладывает по одному столбцу на каждый день внутри области `width` × `height`. */
export function layoutDailyBars(
  days: DayAmount[],
  width: number,
  height: number,
  padding: ChartPadding,
): BarLayout[] {
  if (days.length === 0) {
    return [];
  }

  const plotWidth = Math.max(0, width - padding.left - padding.right);
  const plotHeight = Math.max(0, height - padding.top - padding.bottom);
  const band = plotWidth / days.length;
  const axisMax = niceMax(Math.max(...days.map((day) => day.amount)));

  return days.map((day, index) => {
    const barHeight = axisMax > 0 ? (day.amount / axisMax) * plotHeight : 0;

    return {
      date: day.date,
      amount: day.amount,
      sticker: day.sticker,
      x: padding.left + index * band + (band * BAR_GAP_RATIO) / 2,
      y: padding.top + plotHeight - barHeight,
      width: band * (1 - BAR_GAP_RATIO),
      height: barHeight,
      centerX: padding.left + index * band + band / 2,
    };
  });
}

/** Преобразует категории в строки диаграммы с долями и шириной полос. */
export function categoryRows(categories: CategoryAmount[], totalAmount: number): CategoryRow[] {
  if (categories.length === 0) {
    return [];
  }

  const maxAmount = Math.max(...categories.map((category) => category.amount));

  return categories.map((category) => ({
    categoryId: category.categoryId,
    categoryName: category.categoryName,
    amount: category.amount,
    percent: totalAmount > 0 ? (category.amount / totalAmount) * 100 : 0,
    barPercent: maxAmount > 0 ? (category.amount / maxAmount) * 100 : 0,
  }));
}
