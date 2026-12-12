import { describe, expect, it } from 'vitest';
import type { CategoryAmount, DayAmount } from '@/types/models';
import { categoryRows, layoutDailyBars, niceMax, yAxisTicks, MIN_AXIS_MAX } from '@/utils/charts';

const PADDING = { top: 10, right: 10, bottom: 20, left: 40 };
const WIDTH = 400;
const HEIGHT = 200;

function day(date: string, amount: number): DayAmount {
  return { date, amount, sticker: amount < 500 ? 'Green' : amount <= 2000 ? 'Yellow' : 'Red' };
}

function category(categoryId: string, categoryName: string, amount: number): CategoryAmount {
  return { categoryId, categoryName, amount };
}

describe('niceMax', () => {
  it('niceMax_zeroOrNegative_returnsMinimumAxis', () => {
    expect(niceMax(0)).toBe(MIN_AXIS_MAX);
    expect(niceMax(-100)).toBe(MIN_AXIS_MAX);
    expect(niceMax(Number.NaN)).toBe(MIN_AXIS_MAX);
  });

  it('niceMax_valueAboveRoundNumber_roundsUpToNiceStep', () => {
    const result = niceMax(2_100);

    expect(result).toBeGreaterThanOrEqual(2_100);
    expect(result % 1_000).toBe(0);
  });
});

describe('yAxisTicks', () => {
  it('yAxisTicks_maxAndCount_returnsInclusiveAscendingTicks', () => {
    const ticks = yAxisTicks(100, 4);

    expect(ticks).toEqual([0, 25, 50, 75, 100]);
  });

  it('yAxisTicks_invalidMax_returnsSingleZeroTick', () => {
    expect(yAxisTicks(0, 4)).toEqual([0]);
  });
});

describe('layoutDailyBars', () => {
  it('layoutDailyBars_fullMonth_producesOneBarPerDay', () => {
    const days = [day('2026-12-01', 100), day('2026-12-02', 200), day('2026-12-03', 300)];

    const bars = layoutDailyBars(days, WIDTH, HEIGHT, PADDING);

    expect(bars).toHaveLength(3);
    expect(bars.every((bar) => bar.x >= PADDING.left)).toBe(true);
    expect(bars.every((bar) => bar.x + bar.width <= WIDTH - PADDING.right)).toBe(true);
  });

  it('layoutDailyBars_emptyInput_returnsEmptyArray', () => {
    expect(layoutDailyBars([], WIDTH, HEIGHT, PADDING)).toEqual([]);
  });

  it('layoutDailyBars_zeroAmountDay_hasZeroHeight', () => {
    const bars = layoutDailyBars([day('2026-12-01', 0)], WIDTH, HEIGHT, PADDING);

    expect(bars[0].height).toBe(0);
    expect(bars[0].y).toBe(HEIGHT - PADDING.bottom);
  });

  it('layoutDailyBars_largestDay_scalesToNiceAxis', () => {
    const days = [day('2026-12-01', 400), day('2026-12-02', 800)];

    const bars = layoutDailyBars(days, WIDTH, HEIGHT, PADDING);
    const plotHeight = HEIGHT - PADDING.top - PADDING.bottom;
    const expectedHeight = (800 / niceMax(800)) * plotHeight;

    expect(bars[1].height).toBeCloseTo(expectedHeight, 6);
    expect(bars[1].height).toBeLessThanOrEqual(plotHeight);
  });
});

describe('categoryRows', () => {
  it('categoryRows_emptyInput_returnsEmptyArray', () => {
    expect(categoryRows([], 0)).toEqual([]);
  });

  it('categoryRows_percentages_sumToHundred', () => {
    const rows = categoryRows(
      [category('1', 'Продукты', 300), category('2', 'Такси', 700)],
      1_000,
    );

    const total = rows.reduce((sum, row) => sum + row.percent, 0);

    expect(total).toBeCloseTo(100, 6);
  });

  it('categoryRows_largestCategory_hasFullBar', () => {
    const rows = categoryRows(
      [category('1', 'Продукты', 300), category('2', 'Такси', 700)],
      1_000,
    );

    expect(rows[1].barPercent).toBe(100);
    expect(rows[0].barPercent).toBeCloseTo(42.857, 3);
  });

  it('categoryRows_zeroTotal_leavesPercentagesAtZero', () => {
    const rows = categoryRows([category('1', 'Продукты', 0)], 0);

    expect(rows[0].percent).toBe(0);
  });
});
