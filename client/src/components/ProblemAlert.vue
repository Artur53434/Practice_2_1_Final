<script setup lang="ts">
import { computed } from 'vue';
import type { ApiError } from '@/api/http';

/**
 * Единый блок показа ошибки API: заголовок, описание из detail
 * и перечень ошибок по полям из ValidationProblemDetails.
 */
const props = withDefaults(
  defineProps<{
    error?: ApiError | null;
    title?: string | null;
  }>(),
  {
    error: null,
    title: null,
  },
);

const emit = defineEmits<{
  dismiss: [];
}>();

const heading = computed<string>(() => props.title ?? props.error?.title ?? 'Ошибка');

const fieldErrorLines = computed<string[]>(() => {
  const error = props.error;

  if (!error) {
    return [];
  }

  return Object.entries(error.fieldErrors).map(([field, messages]) => `${field}: ${messages.join(' ')}`);
});
</script>

<template>
  <div v-if="error" class="problem" role="alert">
    <div class="problem__head">
      <strong class="problem__title">{{ heading }}</strong>
      <button class="problem__close" type="button" aria-label="Скрыть сообщение" @click="emit('dismiss')">×</button>
    </div>

    <p class="problem__detail">{{ error.detail }}</p>

    <ul v-if="fieldErrorLines.length > 0" class="problem__fields">
      <li v-for="line in fieldErrorLines" :key="line">{{ line }}</li>
    </ul>
  </div>
</template>

<style scoped>
.problem {
  margin-bottom: var(--space-4);
  padding: var(--space-3);
  border: 1px solid var(--color-danger);
  border-left-width: 4px;
  border-radius: var(--radius-sm);
  background: var(--color-danger-bg);
}

.problem__head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: var(--space-2);
}

.problem__title {
  color: var(--color-danger);
}

.problem__close {
  border: none;
  background: transparent;
  font-size: 1.1rem;
  line-height: 1;
  cursor: pointer;
}

.problem__detail {
  margin: var(--space-1) 0 0;
}

.problem__fields {
  margin: var(--space-2) 0 0;
  padding-left: var(--space-4);
  font-size: 0.9rem;
}
</style>
