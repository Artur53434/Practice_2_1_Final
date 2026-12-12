<script setup lang="ts">
import EmptyState from '@/components/EmptyState.vue';

/**
 * Таблица, управляемая описанием колонок. Не знает о бизнес-сущностях:
 * содержимое ячеек и действия строки передаются через слоты.
 */
withDefaults(
  defineProps<{
    columns: Array<{ key: string; label: string; align?: 'left' | 'right' | 'center'; width?: string }>;
    rows: readonly unknown[];
    rowKey: string;
    loading?: boolean;
    emptyText?: string;
    emptyDescription?: string | null;
    rowClass?: (row: unknown) => string | undefined;
  }>(),
  {
    loading: false,
    emptyText: 'Данных пока нет',
    emptyDescription: null,
    rowClass: undefined,
  },
);

defineSlots<{
  cell(props: { column: { key: string; label: string }; row: unknown; value: unknown }): unknown;
  'row-actions'(props: { row: unknown }): unknown;
  empty(): unknown;
}>();

/** Приводит строку к словарю, чтобы читать значения по ключу колонки. */
function valueOf(row: unknown, key: string): unknown {
  return (row as Record<string, unknown>)[key];
}

/** Ключ строки для :key — значение свойства rowKey. */
function keyOf(row: unknown, key: string): string {
  return String(valueOf(row, key) ?? '');
}
</script>

<template>
  <div class="table-wrap">
    <table class="table">
      <thead>
        <tr>
          <th
            v-for="column in columns"
            :key="column.key"
            scope="col"
            :class="`table__head-cell table__head-cell--${column.align ?? 'left'}`"
            :style="column.width ? { width: column.width } : undefined"
          >
            {{ column.label }}
          </th>
          <th v-if="$slots['row-actions']" scope="col" class="table__head-cell table__head-cell--right">
            Действия
          </th>
        </tr>
      </thead>

      <tbody v-if="loading">
        <tr v-for="index in 3" :key="`skeleton-${index}`" class="table__row table__row--skeleton">
          <td :colspan="columns.length + 1" class="table__cell">
            <span class="skeleton" aria-label="Загрузка данных" />
          </td>
        </tr>
      </tbody>

      <tbody v-else-if="rows.length === 0">
        <tr>
          <td :colspan="columns.length + 1" class="table__cell">
            <slot name="empty">
              <EmptyState :title="emptyText" :description="emptyDescription" />
            </slot>
          </td>
        </tr>
      </tbody>

      <tbody v-else>
        <tr v-for="row in rows" :key="keyOf(row, rowKey)" class="table__row" :class="rowClass?.(row)">
          <td
            v-for="column in columns"
            :key="column.key"
            class="table__cell"
            :class="`table__cell--${column.align ?? 'left'}`"
          >
            <slot name="cell" :column="column" :row="row" :value="valueOf(row, column.key)">
              {{ valueOf(row, column.key) }}
            </slot>
          </td>
          <td v-if="$slots['row-actions']" class="table__cell table__cell--right">
            <slot name="row-actions" :row="row" />
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<style scoped>
.table-wrap {
  overflow-x: auto;
}

.table {
  width: 100%;
  border-collapse: collapse;
}

.table__head-cell {
  padding: var(--space-2);
  border-bottom: 1px solid var(--color-border);
  font-size: 0.85rem;
  text-transform: uppercase;
  letter-spacing: 0.03em;
  color: var(--color-text-muted);
  white-space: nowrap;
}

.table__cell {
  padding: var(--space-3) var(--space-2);
  border-bottom: 1px solid var(--color-border);
  vertical-align: middle;
}

.table__head-cell--left,
.table__cell--left {
  text-align: left;
}

.table__head-cell--right,
.table__cell--right {
  text-align: right;
}

.table__head-cell--center,
.table__cell--center {
  text-align: center;
}

.table__row:hover {
  background: var(--color-bg);
}

.skeleton {
  display: block;
  height: 16px;
  border-radius: var(--radius-sm);
  background: linear-gradient(90deg, var(--color-bg), var(--color-border), var(--color-bg));
}

/* Строки неактивных сущностей приглушаются одинаково во всех справочниках. */
:deep(.row--inactive) {
  color: var(--color-text-muted);
  background: var(--color-bg);
}

/* На узких экранах таблица превращается в карточки: скрываем заголовок и печатаем подписи. */
@media (max-width: 720px) {
  .table thead {
    display: none;
  }

  .table__row {
    display: block;
    border-bottom: 1px solid var(--color-border);
    padding: var(--space-2) 0;
  }

  .table__cell {
    display: flex;
    justify-content: space-between;
    gap: var(--space-3);
    border: none;
    padding: var(--space-1) var(--space-2);
    text-align: left;
  }
}
</style>
