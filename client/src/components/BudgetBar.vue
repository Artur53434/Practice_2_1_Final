<script setup lang="ts">
import { computed } from 'vue';
import { formatRub } from '@/utils/money';

/** Полоса «факт против бюджета» с переполнением красным цветом. */
const props = withDefaults(
  defineProps<{
    budget: number;
    actual: number;
    remaining?: number | null;
    showValues?: boolean;
  }>(),
  {
    remaining: null,
    showValues: true,
  },
);

const hasBudget = computed<boolean>(() => props.budget > 0);
const isOverflow = computed<boolean>(() => hasBudget.value && props.actual > props.budget);
const percent = computed<number>(() =>
  hasBudget.value ? Math.min(100, Math.round((props.actual / props.budget) * 100)) : 0,
);
const remainingValue = computed<number>(() =>
  props.remaining === null ? props.budget - props.actual : props.remaining,
);
</script>

<template>
  <div class="budget-bar">
    <div class="budget-bar__track" role="img" :aria-label="`Израсходовано ${percent}% бюджета`">
      <div
        v-if="hasBudget"
        class="budget-bar__fill"
        :class="{ 'budget-bar__fill--overflow': isOverflow }"
        :style="{ width: `${percent}%` }"
      />
    </div>

    <p v-if="showValues" class="budget-bar__caption">
      <template v-if="hasBudget">
        {{ formatRub(actual) }} из {{ formatRub(budget) }} · {{ percent }}% ·
        <span :class="{ 'budget-bar__over': isOverflow }">
          {{ isOverflow ? 'перерасход' : 'осталось' }} {{ formatRub(Math.abs(remainingValue)) }}
        </span>
      </template>
      <template v-else>Бюджет не задан, факт {{ formatRub(actual) }}</template>
    </p>
  </div>
</template>

<style scoped>
.budget-bar {
  min-width: 180px;
}

.budget-bar__track {
  height: 8px;
  border-radius: 999px;
  background: var(--color-bg);
  overflow: hidden;
}

.budget-bar__fill {
  height: 100%;
  background: var(--color-success);
}

.budget-bar__fill--overflow {
  background: var(--color-danger);
}

.budget-bar__caption {
  margin: var(--space-1) 0 0;
  font-size: 0.85rem;
  color: var(--color-text-muted);
}

.budget-bar__over {
  color: var(--color-danger);
  font-weight: 600;
}
</style>
