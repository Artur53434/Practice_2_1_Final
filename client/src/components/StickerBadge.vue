<script setup lang="ts">
import { computed } from 'vue';
import type { DaySticker } from '@/types/models';
import { formatDateRu } from '@/utils/date';
import { formatRub } from '@/utils/money';

/**
 * Цветной стикер дня. Пороговые значения (500 / 2000 ₽) считает сервер,
 * здесь только сопоставление пришедшего значения с оформлением и подписью.
 */
const props = withDefaults(
  defineProps<{
    sticker: DaySticker;
    totalAmount: number;
    date?: string | null;
    compact?: boolean;
  }>(),
  {
    date: null,
    compact: false,
  },
);

const presentation: Record<DaySticker, { cssClass: string; caption: string }> = {
  Green: { cssClass: 'sticker--green', caption: 'День прошёл экономно' },
  Yellow: { cssClass: 'sticker--yellow', caption: 'Траты в пределах обычного' },
  Red: { cssClass: 'sticker--red', caption: 'День был затратным' },
};

const current = computed(() => presentation[props.sticker]);
const dateCaption = computed<string | null>(() => (props.date === null ? null : formatDateRu(props.date)));
</script>

<template>
  <div class="sticker" :class="[current.cssClass, { 'sticker--compact': compact }]" role="status">
    <span class="sticker__dot" aria-hidden="true" />
    <div class="sticker__body">
      <span class="sticker__caption">{{ current.caption }}</span>
      <span class="sticker__amount">
        {{ formatRub(totalAmount) }}
        <template v-if="dateCaption"> · {{ dateCaption }}</template>
      </span>
    </div>
  </div>
</template>

<style scoped>
.sticker {
  display: inline-flex;
  align-items: center;
  gap: var(--space-3);
  padding: var(--space-3) var(--space-4);
  border-radius: var(--radius-md);
  border: 1px solid transparent;
}

.sticker--compact {
  padding: var(--space-2) var(--space-3);
}

.sticker__dot {
  width: 12px;
  height: 12px;
  border-radius: 50%;
  background: currentColor;
  flex: none;
}

.sticker__body {
  display: flex;
  flex-direction: column;
}

.sticker__caption {
  font-weight: 600;
}

.sticker__amount {
  font-size: 0.9rem;
  opacity: 0.85;
}

.sticker--green {
  background: var(--color-sticker-green-bg);
  color: var(--color-sticker-green-fg);
}

.sticker--yellow {
  background: var(--color-sticker-yellow-bg);
  color: var(--color-sticker-yellow-fg);
}

.sticker--red {
  background: var(--color-sticker-red-bg);
  color: var(--color-sticker-red-fg);
}
</style>
