<script setup lang="ts">
import { onMounted, ref } from 'vue';
import { useRouter } from 'vue-router';
import { normalizeApiError, type ApiError } from '@/api/http';
import ConfirmDialog from '@/components/ConfirmDialog.vue';
import DataTable from '@/components/DataTable.vue';
import DatePicker from '@/components/DatePicker.vue';
import MonthPicker from '@/components/MonthPicker.vue';
import PaginationBar from '@/components/PaginationBar.vue';
import ProblemAlert from '@/components/ProblemAlert.vue';
import StickerBadge from '@/components/StickerBadge.vue';
import { useAnalyticsStore } from '@/stores/analytics';
import { useNotificationsStore } from '@/stores/notifications';
import { useTransactionsStore, type TransactionFilterMode } from '@/stores/transactions';
import type { Transaction } from '@/types/models';
import { formatDateRu } from '@/utils/date';
import { formatRub } from '@/utils/money';

const router = useRouter();
const transactionsStore = useTransactionsStore();
const analyticsStore = useAnalyticsStore();
const notifications = useNotificationsStore();

const modeOptions: Array<{ value: TransactionFilterMode; label: string }> = [
  { value: 'all', label: 'Всё время' },
  { value: 'day', label: 'День' },
  { value: 'month', label: 'Месяц' },
];

const columns = [
  { key: 'date', label: 'Дата' },
  { key: 'amount', label: 'Сумма', align: 'right' as const },
  { key: 'expenseItemName', label: 'Статья' },
  { key: 'categoryName', label: 'Категория' },
  { key: 'comment', label: 'Комментарий' },
];

const problem = ref<ApiError | null>(null);
const confirmTarget = ref<Transaction | null>(null);
const deleting = ref(false);

const confirmMessage = ref<string>('');

/** Запись строки таблицы как транзакция. */
function asTransaction(row: unknown): Transaction {
  return row as Transaction;
}

function formatTransactionDate(row: unknown): string {
  return formatDateRu(asTransaction(row).date);
}

function formatTransactionAmount(row: unknown): string {
  return formatRub(asTransaction(row).amount);
}

function commentOf(row: unknown): string {
  return asTransaction(row).comment ?? '—';
}

async function onModeChange(next: TransactionFilterMode): Promise<void> {
  try {
    await transactionsStore.setMode(next);
    problem.value = null;
    await refreshSticker();
  } catch (caught) {
    problem.value = normalizeApiError(caught);
  }
}

async function onDateChange(value: string): Promise<void> {
  if (value.length === 0) {
    return;
  }

  try {
    await transactionsStore.setDate(value);
    problem.value = null;
    await refreshSticker();
  } catch (caught) {
    problem.value = normalizeApiError(caught);
  }
}

async function onMonthChange(value: string): Promise<void> {
  if (value.length === 0) {
    return;
  }

  try {
    await transactionsStore.setMonth(value);
    problem.value = null;
  } catch (caught) {
    problem.value = normalizeApiError(caught);
  }
}

async function onPageChange(next: number): Promise<void> {
  try {
    await transactionsStore.setPage(next);
    problem.value = null;
  } catch (caught) {
    problem.value = normalizeApiError(caught);
  }
}

async function onPageSizeChange(next: number): Promise<void> {
  try {
    await transactionsStore.setPageSize(next);
    problem.value = null;
  } catch (caught) {
    problem.value = normalizeApiError(caught);
  }
}

async function refreshSticker(): Promise<void> {
  // Стикер нужен только в режиме дня: он относится к конкретной дате.
  if (transactionsStore.mode !== 'day') {
    return;
  }

  try {
    await analyticsStore.fetchDaily(transactionsStore.date, true);
  } catch (caught) {
    problem.value = normalizeApiError(caught);
  }
}

function openEdit(transaction: Transaction): void {
  void router.push({ name: 'transaction-edit', params: { id: transaction.id } });
}

function askDelete(transaction: Transaction): void {
  confirmTarget.value = transaction;
  confirmMessage.value = `Удалить транзакцию от ${formatDateRu(transaction.date)} на ${formatRub(transaction.amount)}?`;
}

async function confirmDelete(): Promise<void> {
  const target = confirmTarget.value;

  if (target === null) {
    return;
  }

  deleting.value = true;

  try {
    await transactionsStore.remove(target.id);
    notifications.push('success', 'Транзакция удалена.');
    problem.value = null;
  } catch (caught) {
    problem.value = normalizeApiError(caught);
  } finally {
    confirmTarget.value = null;
    deleting.value = false;
  }
}

onMounted(() => {
  void (async () => {
    try {
      await transactionsStore.fetchPage();
      await refreshSticker();
    } catch (caught) {
      problem.value = normalizeApiError(caught);
    }
  })();
});
</script>

<template>
  <section class="card">
    <header class="page-header">
      <h2>Транзакции расходов</h2>
      <button class="btn btn--primary" type="button" @click="router.push({ name: 'transaction-create' })">
        Добавить транзакцию
      </button>
    </header>

    <div class="filters">
      <div class="mode-switch" role="group" aria-label="Период">
        <button
          v-for="option in modeOptions"
          :key="option.value"
          class="mode-switch__button"
          :class="{ 'mode-switch__button--active': transactionsStore.mode === option.value }"
          type="button"
          :aria-pressed="transactionsStore.mode === option.value"
          @click="onModeChange(option.value)"
        >
          {{ option.label }}
        </button>
      </div>

      <div class="filters__period">
        <DatePicker
          v-if="transactionsStore.mode === 'day'"
          :model-value="transactionsStore.date"
          label="День"
          @update:model-value="onDateChange"
        />
        <MonthPicker
          v-if="transactionsStore.mode === 'month'"
          :model-value="transactionsStore.month"
          label="Месяц"
          @update:model-value="onMonthChange"
        />
      </div>
    </div>

    <div v-if="transactionsStore.mode === 'day'" class="sticker-row">
      <StickerBadge
        v-if="analyticsStore.daily"
        :sticker="analyticsStore.daily.sticker"
        :total-amount="analyticsStore.daily.totalAmount"
        :date="analyticsStore.daily.date"
      />
      <p v-else class="muted">Итог дня загружается…</p>
    </div>

    <ProblemAlert :error="problem" @dismiss="problem = null" />

    <DataTable
      :columns="columns"
      :rows="transactionsStore.items"
      row-key="id"
      :loading="transactionsStore.isLoading"
      empty-text="Транзакций за выбранный период нет"
      empty-description="Добавьте транзакцию или измените период фильтра."
    >
      <template #cell="{ column, row }">
        <template v-if="column.key === 'date'">{{ formatTransactionDate(row) }}</template>
        <template v-else-if="column.key === 'amount'">{{ formatTransactionAmount(row) }}</template>
        <template v-else-if="column.key === 'comment'">{{ commentOf(row) }}</template>
        <template v-else-if="column.key === 'expenseItemName'">{{ asTransaction(row).expenseItemName }}</template>
        <template v-else>{{ asTransaction(row).categoryName }}</template>
      </template>

      <template #row-actions="{ row }">
        <div class="row-actions">
          <button class="btn btn--link" type="button" @click="openEdit(asTransaction(row))">Изменить</button>
          <button class="btn btn--link btn--link-danger" type="button" @click="askDelete(asTransaction(row))">
            Удалить
          </button>
        </div>
      </template>
    </DataTable>

    <PaginationBar
      :page="transactionsStore.page"
      :page-size="transactionsStore.pageSize"
      :total-count="transactionsStore.totalCount"
      :total-pages="transactionsStore.totalPages"
      :disabled="transactionsStore.isLoading"
      @update:page="onPageChange"
      @update:page-size="onPageSizeChange"
    />
  </section>

  <ConfirmDialog
    :open="confirmTarget !== null"
    title="Удаление транзакции"
    :message="confirmMessage"
    :busy="deleting"
    @confirm="confirmDelete"
    @cancel="confirmTarget = null"
  />
</template>

<style scoped>
.page-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: var(--space-3);
  margin-bottom: var(--space-3);
}

.page-header h2 {
  margin: 0;
}

.filters {
  display: flex;
  flex-wrap: wrap;
  align-items: flex-start;
  gap: var(--space-4);
  margin-bottom: var(--space-3);
}

.filters__period {
  min-width: 200px;
}

.mode-switch {
  display: inline-flex;
  border: 1px solid var(--color-border);
  border-radius: var(--radius-sm);
  overflow: hidden;
}

.mode-switch__button {
  padding: var(--space-2) var(--space-3);
  border: none;
  background: var(--color-surface);
  color: var(--color-text);
  font: inherit;
  cursor: pointer;
}

.mode-switch__button + .mode-switch__button {
  border-left: 1px solid var(--color-border);
}

.mode-switch__button--active {
  background: var(--color-primary);
  color: var(--color-on-primary);
}

.row-actions {
  display: inline-flex;
  gap: var(--space-1);
}

.sticker-row {
  margin-bottom: var(--space-3);
}
</style>
