<script setup lang="ts">
import { computed } from 'vue';
import type { CategoryAmount } from '@/types/models';
import { categoryRows, type CategoryRow } from '@/utils/charts';
import { formatRub } from '@/utils/money';

/**
 * Горизонтальные полосы трат по категориям за день.
 * Полосы декоративны, значения продублированы текстом — цвет не является
 * единственным носителем информации.
 */
const props = withDefaults(
  defineProps<{
    categories: CategoryAmount[];
    totalAmount: number;
    loading?: boolean;
  }>(),
  {
    loading: false,
  },
);

const rows = computed<CategoryRow[]>(() => categoryRows(props.categories, props.totalAmount));
</script>

<template>
  <div class="category-chart">
    <p v-if="loading" class="muted">Загрузка…</p>

    <p v-else-if="rows.length === 0" class="muted">За выбранный день расходов нет.</p>

    <ul v-else class="category-chart__list">
      <li v-for="row in rows" :key="row.categoryId" class="category-chart__row">
        <div class="category-chart__head">
          <span class="category-chart__name" :title="row.categoryName">{{ row.categoryName }}</span>
          <span class="category-chart__value">
            {{ formatRub(row.amount) }} · {{ Math.round(row.percent) }}%
          </span>
        </div>
        <div class="category-chart__track" aria-hidden="true">
          <div class="category-chart__bar" :style="{ width: `${row.barPercent}%` }" />
        </div>
      </li>
    </ul>
  </div>
</template>

<style scoped>
.category-chart__list {
  margin: 0;
  padding: 0;
  list-style: none;
}

.category-chart__row + .category-chart__row {
  margin-top: var(--space-3);
}

.category-chart__head {
  display: flex;
  align-items: baseline;
  justify-content: space-between;
  gap: var(--space-3);
  margin-bottom: var(--space-1);
}

.category-chart__name {
  font-weight: 600;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.category-chart__value {
  flex: none;
  color: var(--color-text-muted);
  font-size: 0.9rem;
}

.category-chart__track {
  height: 10px;
  border-radius: 999px;
  background: var(--color-bg);
  border: 1px solid var(--color-border);
  overflow: hidden;
}

.category-chart__bar {
  height: 100%;
  min-width: 2px;
  background: var(--color-primary);
}
</style>
