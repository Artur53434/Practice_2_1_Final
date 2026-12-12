<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue';
import { normalizeApiError, type ApiError } from '@/api/http';
import BudgetBar from '@/components/BudgetBar.vue';
import DataTable from '@/components/DataTable.vue';
import MonthPicker from '@/components/MonthPicker.vue';
import ProblemAlert from '@/components/ProblemAlert.vue';
import { useAnalyticsStore } from '@/stores/analytics';
import type { CategoryBudget } from '@/types/models';
import { formatMonthRu, thisApiMonth } from '@/utils/date';
import { formatRub } from '@/utils/money';

const analytics = useAnalyticsStore();

const columns = [
  { key: 'categoryName', label: 'Категория' },
  { key: 'monthlyBudget', label: 'Бюджет', align: 'right' as const },
  { key: 'actualTotal', label: 'Факт', align: 'right' as const },
  { key: 'remaining', label: 'Остаток', align: 'right' as const },
  { key: 'progress', label: 'Исполнение бюджета' },
];

const month = ref(thisApiMonth());
const problem = ref<ApiError | null>(null);

const categories = computed<CategoryBudget[]>(() => analytics.monthly?.categories ?? []);
const isLoading = computed<boolean>(() => analytics.isLoadingMonthly);

const totalBudget = computed<number>(() => analytics.monthly?.totalBudget ?? 0);
const totalActual = computed<number>(() => analytics.monthly?.totalActual ?? 0);
const delta = computed<number>(() => totalBudget.value - totalActual.value);
const monthCaption = computed<string>(() => formatMonthRu(month.value));

/** Запись строки таблицы как строка отчёта по категории. */
function asBudget(row: unknown): CategoryBudget {
  return row as CategoryBudget;
}

function budgetOf(row: unknown): string {
  return formatRub(asBudget(row).monthlyBudget);
}

function actualOf(row: unknown): string {
  return formatRub(asBudget(row).actualTotal);
}

function remainingOf(row: unknown): string {
  return formatRub(asBudget(row).remaining);
}

/** Неактивные категории приглушаются: они не участвуют в текущем бюджетировании. */
function rowClassOf(row: unknown): string | undefined {
  return asBudget(row).isActive ? undefined : 'row--inactive';
}

async function load(force = false): Promise<void> {
  try {
    await analytics.fetchMonthly(month.value, force);
    problem.value = null;
  } catch (caught) {
    problem.value = normalizeApiError(caught);
  }
}

onMounted(() => {
  void load(true);
});

watch(month, () => {
  void load(true);
});
</script>

<template>
  <section class="card">
    <header class="page-header">
      <h2>Бюджет месяца</h2>
      <span class="muted">{{ monthCaption }}</span>
    </header>

    <div class="filters">
      <MonthPicker v-model="month" label="Месяц" />
    </div>

    <ProblemAlert :error="problem" @dismiss="problem = null" />

    <div class="summary">
      <div class="summary__item">
        <span class="summary__label">Бюджет</span>
        <span class="summary__value">{{ formatRub(totalBudget) }}</span>
      </div>
      <div class="summary__item">
        <span class="summary__label">Факт</span>
        <span class="summary__value">{{ formatRub(totalActual) }}</span>
      </div>
      <div class="summary__item">
        <span class="summary__label">{{ delta >= 0 ? 'Осталось' : 'Перерасход' }}</span>
        <span class="summary__value" :class="{ 'summary__value--over': delta < 0 }">
          {{ formatRub(Math.abs(delta)) }}
        </span>
      </div>
    </div>

    <DataTable
      :columns="columns"
      :rows="categories"
      row-key="categoryId"
      :loading="isLoading"
      :row-class="rowClassOf"
      empty-text="За этот месяц ещё нет данных"
      empty-description="Добавьте транзакции или задайте бюджеты категориям."
    >
      <template #cell="{ column, row }">
        <template v-if="column.key === 'monthlyBudget'">{{ budgetOf(row) }}</template>
        <template v-else-if="column.key === 'actualTotal'">{{ actualOf(row) }}</template>
        <template v-else-if="column.key === 'remaining'">{{ remainingOf(row) }}</template>
        <template v-else-if="column.key === 'progress'">
          <BudgetBar
            :budget="asBudget(row).monthlyBudget"
            :actual="asBudget(row).actualTotal"
            :remaining="asBudget(row).remaining"
            :show-values="false"
          />
        </template>
        <template v-else>
          {{ asBudget(row).categoryName }}
          <span v-if="!asBudget(row).isActive" class="badge">Неактивна</span>
        </template>
      </template>
    </DataTable>
  </section>
</template>

<style scoped>
.page-header {
  display: flex;
  align-items: baseline;
  justify-content: space-between;
  gap: var(--space-3);
  margin-bottom: var(--space-3);
}

.page-header h2 {
  margin: 0;
}

.filters {
  max-width: 240px;
}

.summary {
  display: flex;
  flex-wrap: wrap;
  gap: var(--space-5);
  margin-bottom: var(--space-4);
  padding: var(--space-3) var(--space-4);
  border-radius: var(--radius-md);
  background: var(--color-bg);
}

.summary__item {
  display: flex;
  flex-direction: column;
}

.summary__label {
  font-size: 0.85rem;
  color: var(--color-text-muted);
}

.summary__value {
  font-size: 1.15rem;
  font-weight: 600;
}

.summary__value--over {
  color: var(--color-danger);
}

.badge {
  display: inline-block;
  margin-left: var(--space-2);
  padding: 1px var(--space-2);
  border-radius: var(--radius-sm);
  background: var(--color-bg);
  color: var(--color-text-muted);
  font-size: 0.75rem;
}
</style>
