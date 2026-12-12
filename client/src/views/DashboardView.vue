<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue';
import { useRouter } from 'vue-router';
import { normalizeApiError, type ApiError } from '@/api/http';
import CategoryBarChart from '@/components/CategoryBarChart.vue';
import DailyBarChart from '@/components/DailyBarChart.vue';
import ProblemAlert from '@/components/ProblemAlert.vue';
import StickerBadge from '@/components/StickerBadge.vue';
import { useAnalyticsStore } from '@/stores/analytics';
import { formatDateRu, thisApiMonth, todayApiDate } from '@/utils/date';

const router = useRouter();
const analytics = useAnalyticsStore();
const problem = ref<ApiError | null>(null);

/** Дата «сегодня» фиксируется при открытии экрана, чтобы не меняться в течение сеанса. */
const today = todayApiDate();

/** Период диаграммы по категориям: конкретный день. */
const categoryDate = ref<string>(today);
/** Период графика по дням: конкретный месяц. */
const seriesMonth = ref<string>(thisApiMonth());

const daily = computed(() => analytics.daily);
const isLoading = computed<boolean>(() => analytics.isLoadingDaily);

const breakdown = computed(() => analytics.byCategory);
const series = computed(() => analytics.dailySeries);

async function load(): Promise<void> {
  try {
    await Promise.all([
      analytics.fetchDaily(today, true),
      analytics.fetchByCategory(categoryDate.value, true),
      analytics.fetchDailySeries(seriesMonth.value, true),
    ]);
    problem.value = null;
  } catch (caught) {
    problem.value = normalizeApiError(caught);
  }
}

async function reloadCategories(): Promise<void> {
  try {
    await analytics.fetchByCategory(categoryDate.value, true);
    problem.value = null;
  } catch (caught) {
    problem.value = normalizeApiError(caught);
  }
}

async function reloadSeries(): Promise<void> {
  try {
    await analytics.fetchDailySeries(seriesMonth.value, true);
    problem.value = null;
  } catch (caught) {
    problem.value = normalizeApiError(caught);
  }
}

onMounted(() => {
  void load();
});

watch(categoryDate, () => {
  void reloadCategories();
});

watch(seriesMonth, () => {
  void reloadSeries();
});
</script>

<template>
  <section class="card">
    <header class="page-header">
      <h2>Сегодня</h2>
      <span class="muted">{{ formatDateRu(today) }}</span>
    </header>

    <ProblemAlert :error="problem" @dismiss="problem = null" />

    <p v-if="isLoading" class="muted">Загрузка итога дня…</p>

    <template v-else-if="daily">
      <StickerBadge :sticker="daily.sticker" :total-amount="daily.totalAmount" />
      <p v-if="daily.totalAmount === 0" class="muted empty-note">
        Сегодня трат ещё нет — день пока проходит экономно.
      </p>
    </template>

    <div class="actions">
      <button class="btn btn--primary" type="button" @click="router.push({ name: 'transaction-create' })">
        Добавить транзакцию
      </button>
    </div>
  </section>

  <section class="card">
    <header class="page-header">
      <h2>Расходы по категориям</h2>
      <label class="picker">
        <span class="visually-hidden">День для диаграммы по категориям</span>
        <input v-model="categoryDate" type="date" :max="today" />
      </label>
    </header>

    <CategoryBarChart
      :categories="breakdown?.categories ?? []"
      :total-amount="breakdown?.totalAmount ?? 0"
      :loading="analytics.isLoadingByCategory"
    />
  </section>

  <section class="card">
    <header class="page-header">
      <h2>Расходы по дням</h2>
      <label class="picker">
        <span class="visually-hidden">Месяц для графика по дням</span>
        <input v-model="seriesMonth" type="month" />
      </label>
    </header>

    <DailyBarChart
      :days="series?.days ?? []"
      :month="seriesMonth"
      :total-amount="series?.totalAmount ?? 0"
      :loading="analytics.isLoadingDailySeries"
    />
  </section>
</template>

<style scoped>
.page-header {
  display: flex;
  flex-wrap: wrap;
  align-items: baseline;
  justify-content: space-between;
  gap: var(--space-3);
  margin-bottom: var(--space-3);
}

.page-header h2 {
  margin: 0;
}

.empty-note {
  margin: var(--space-2) 0 0;
}

.actions {
  display: flex;
  flex-wrap: wrap;
  gap: var(--space-2);
  margin-top: var(--space-4);
}

.picker input {
  padding: var(--space-1) var(--space-2);
  border: 1px solid var(--color-border);
  border-radius: var(--radius-sm);
  background: var(--color-surface);
  color: var(--color-text);
  font: inherit;
}
</style>
