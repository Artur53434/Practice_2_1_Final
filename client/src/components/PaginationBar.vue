<script setup lang="ts">
import { computed } from 'vue';

/** Панель постраничной навигации; при пустом результате не отображается. */
const props = withDefaults(
  defineProps<{
    page: number;
    pageSize: number;
    totalCount: number;
    totalPages: number;
    pageSizeOptions?: number[];
    disabled?: boolean;
  }>(),
  {
    pageSizeOptions: () => [10, 20, 50, 100],
    disabled: false,
  },
);

const emit = defineEmits<{
  'update:page': [value: number];
  'update:pageSize': [value: number];
}>();

const isFirstPage = computed<boolean>(() => props.page <= 1);
const isLastPage = computed<boolean>(() => props.page >= props.totalPages);

function goToPage(next: number): void {
  if (props.disabled) {
    return;
  }

  emit('update:page', next);
}

function onPageSizeChange(event: Event): void {
  const next = Number((event.target as HTMLSelectElement).value);

  if (Number.isFinite(next) && next > 0) {
    emit('update:pageSize', next);
  }
}
</script>

<template>
  <div v-if="totalCount > 0" class="pagination">
    <span class="pagination__summary">
      Всего: {{ totalCount }} · стр. {{ page }} из {{ totalPages }}
    </span>

    <div class="pagination__controls">
      <label class="pagination__size">
        На странице
        <select :value="pageSize" :disabled="disabled" @change="onPageSizeChange">
          <option v-for="option in pageSizeOptions" :key="option" :value="option">{{ option }}</option>
        </select>
      </label>

      <button class="btn" type="button" :disabled="disabled || isFirstPage" @click="goToPage(page - 1)">
        Назад
      </button>
      <button class="btn" type="button" :disabled="disabled || isLastPage" @click="goToPage(page + 1)">
        Вперёд
      </button>
    </div>
  </div>
</template>

<style scoped>
.pagination {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  justify-content: space-between;
  gap: var(--space-3);
  margin-top: var(--space-3);
  padding-top: var(--space-3);
  border-top: 1px solid var(--color-border);
}

.pagination__summary {
  color: var(--color-text-muted);
  font-size: 0.9rem;
}

.pagination__controls {
  display: flex;
  align-items: center;
  gap: var(--space-2);
}

.pagination__size {
  display: inline-flex;
  align-items: center;
  gap: var(--space-1);
  font-size: 0.9rem;
  color: var(--color-text-muted);
}

.pagination__size select {
  padding: var(--space-1) var(--space-2);
  border: 1px solid var(--color-border);
  border-radius: var(--radius-sm);
  font: inherit;
  background: var(--color-surface);
  color: var(--color-text);
}
</style>
