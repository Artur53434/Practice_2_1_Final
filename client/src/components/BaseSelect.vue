<script setup lang="ts">
import { computed, useId } from 'vue';

/** Выпадающий список с подписью, заглушкой и блокировкой отдельных вариантов. */
const props = withDefaults(
  defineProps<{
    modelValue: string | null | undefined;
    label: string;
    options: Array<{ value: string; label: string; disabled?: boolean }>;
    placeholder?: string;
    error?: string | null;
    hint?: string | null;
    disabled?: boolean;
    required?: boolean;
  }>(),
  {
    placeholder: 'Выберите значение',
    error: null,
    hint: null,
    disabled: false,
    required: false,
  },
);

const emit = defineEmits<{
  'update:modelValue': [value: string];
}>();

const generatedId = useId();
const selectId = computed(() => `select-${generatedId}`);
const errorId = computed(() => `${selectId.value}-error`);
/** Пустое значение нельзя выбрать из placeholder — оно служит только подсказкой. */
const hasValue = computed(() => props.modelValue !== null && props.modelValue !== '');

function onChange(event: Event): void {
  emit('update:modelValue', (event.target as HTMLSelectElement).value);
}
</script>

<template>
  <div class="field">
    <label class="field__label" :for="selectId">
      {{ label }}
      <span v-if="required" class="field__required" aria-hidden="true">*</span>
    </label>

    <select
      :id="selectId"
      class="field__control"
      :class="{ 'field__control--invalid': error }"
      :value="modelValue ?? ''"
      :disabled="disabled"
      :required="required"
      :aria-invalid="Boolean(error)"
      :aria-describedby="error ? errorId : undefined"
      @change="onChange"
    >
      <option value="" disabled :selected="!hasValue">{{ placeholder }}</option>
      <option v-for="option in options" :key="option.value" :value="option.value" :disabled="option.disabled">
        {{ option.label }}
      </option>
    </select>

    <p v-if="error" :id="errorId" class="field__error">{{ error }}</p>
    <p v-else-if="hint" class="field__hint">{{ hint }}</p>
  </div>
</template>

<style scoped>
.field {
  display: flex;
  flex-direction: column;
  gap: var(--space-1);
  margin-bottom: var(--space-3);
}

.field__label {
  font-weight: 600;
  font-size: 0.9rem;
}

.field__required {
  color: var(--color-danger);
}

.field__control {
  padding: var(--space-2);
  border: 1px solid var(--color-border);
  border-radius: var(--radius-sm);
  font: inherit;
  background: var(--color-surface);
  color: var(--color-text);
}

.field__control:disabled {
  background: var(--color-bg);
  color: var(--color-text-muted);
}

.field__control--invalid {
  border-color: var(--color-danger);
}

.field__error {
  margin: 0;
  color: var(--color-danger);
  font-size: 0.85rem;
}

.field__hint {
  margin: 0;
  color: var(--color-text-muted);
  font-size: 0.85rem;
}
</style>
