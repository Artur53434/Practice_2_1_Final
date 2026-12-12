<script setup lang="ts">
import { computed } from 'vue';
import type { DayAmount, DaySticker } from '@/types/models';
import { layoutDailyBars, niceMax, yAxisTicks, type BarLayout, type ChartPadding } from '@/utils/charts';
import { formatDateRu } from '@/utils/date';
import { formatRub } from '@/utils/money';

/**
 * Столбчатая диаграмма трат по дням месяца.
 * Столбцы окрашены по стикеру дня, значения доступны через нативный <title>,
 * а пороги продублированы текстовой легендой.
 */
const props = withDefaults(
  defineProps<{
    days: DayAmount[];
    /** Месяц в формате 'yyyy-MM' — используется в подписи для скринридера. */
    month: string;
    totalAmount: number;
    loading?: boolean;
  }>(),
  {
    loading: false,
  },
);

const VIEW_WIDTH = 720;
const VIEW_HEIGHT = 240;
const PADDING: ChartPadding = { top: 12, right: 12, bottom: 28, left: 64 };
const TICK_COUNT = 4;

const stickerFill: Record<DaySticker, string> = {
  Green: 'var(--color-sticker-green-fg)',
  Yellow: 'var(--color-sticker-yellow-fg)',
  Red: 'var(--color-sticker-red-fg)',
};

const bars = computed<BarLayout[]>(() => layoutDailyBars(props.days, VIEW_WIDTH, VIEW_HEIGHT, PADDING));

const axisMax = computed<number>(() => niceMax(Math.max(...props.days.map((day) => day.amount), 0)));

const ticks = computed<number[]>(() => yAxisTicks(axisMax.value, TICK_COUNT));

/** Позиция отметки оси по вертикали. */
function tickY(value: number): number {
  const plotHeight = VIEW_HEIGHT - PADDING.top - PADDING.bottom;

  return PADDING.top + plotHeight - (value / axisMax.value) * plotHeight;
}

/** Подпись дня показываем не для каждого столбца, иначе на телефоне они наезжают. */
function shouldShowDayLabel(index: number, total: number): boolean {
  const dayNumber = index + 1;

  return dayNumber === 1 || dayNumber % 5 === 0 || dayNumber === total;
}

const ariaLabel = computed<string>(() =>
  `Столбчатая диаграмма расходов по дням за ${props.month}: итого ${formatRub(props.totalAmount)}`,
);
</script>

<template>
  <div class="daily-chart">
    <p v-if="loading" class="muted">Загрузка…</p>

    <template v-else>
      <svg
        v-if="totalAmount > 0"
        class="daily-chart__svg"
        :viewBox="`0 0 ${VIEW_WIDTH} ${VIEW_HEIGHT}`"
        preserveAspectRatio="xMidYMid meet"
        role="img"
        :aria-label="ariaLabel"
      >
        <g>
          <line
            v-for="tick in ticks"
            :key="`grid-${tick}`"
            :x1="PADDING.left"
            :x2="VIEW_WIDTH - PADDING.right"
            :y1="tickY(tick)"
            :y2="tickY(tick)"
            stroke="var(--color-border)"
            stroke-width="1"
          />
          <text
            v-for="tick in ticks"
            :key="`label-${tick}`"
            :x="PADDING.left - 8"
            :y="tickY(tick) + 4"
            text-anchor="end"
            font-size="11"
            fill="var(--color-text-muted)"
          >
            {{ formatRub(tick) }}
          </text>
        </g>

        <g>
          <rect
            v-for="bar in bars"
            :key="bar.date"
            :x="bar.x"
            :y="bar.y"
            :width="bar.width"
            :height="Math.max(bar.height, bar.amount > 0 ? 1 : 0)"
            rx="2"
            :fill="stickerFill[bar.sticker]"
          >
            <title>{{ formatDateRu(bar.date) }}: {{ formatRub(bar.amount) }}</title>
          </rect>
        </g>

        <g>
          <text
            v-for="(bar, index) in bars"
            v-show="shouldShowDayLabel(index, bars.length)"
            :key="`day-${bar.date}`"
            :x="bar.centerX"
            :y="VIEW_HEIGHT - 8"
            text-anchor="middle"
            font-size="11"
            fill="var(--color-text-muted)"
          >
            {{ index + 1 }}
          </text>
        </g>
      </svg>

      <p v-else class="muted">За этот месяц расходов пока нет.</p>

      <ul class="daily-chart__legend">
        <li><span class="daily-chart__swatch daily-chart__swatch--green" aria-hidden="true" />до 500 ₽ — экономно</li>
        <li><span class="daily-chart__swatch daily-chart__swatch--yellow" aria-hidden="true" />500–2000 ₽ — обычно</li>
        <li><span class="daily-chart__swatch daily-chart__swatch--red" aria-hidden="true" />свыше 2000 ₽ — затратно</li>
      </ul>
    </template>
  </div>
</template>

<style scoped>
.daily-chart__svg {
  display: block;
  width: 100%;
  height: auto;
}

.daily-chart__legend {
  display: flex;
  flex-wrap: wrap;
  gap: var(--space-3);
  margin: var(--space-2) 0 0;
  padding: 0;
  list-style: none;
  font-size: 0.85rem;
  color: var(--color-text-muted);
}

.daily-chart__legend li {
  display: inline-flex;
  align-items: center;
  gap: var(--space-1);
}

.daily-chart__swatch {
  width: 10px;
  height: 10px;
  border-radius: 2px;
}

.daily-chart__swatch--green {
  background: var(--color-sticker-green-fg);
}

.daily-chart__swatch--yellow {
  background: var(--color-sticker-yellow-fg);
}

.daily-chart__swatch--red {
  background: var(--color-sticker-red-fg);
}
</style>
