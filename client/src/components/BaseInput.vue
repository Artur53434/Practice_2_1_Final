<script setup lang="ts">
import { computed, useId } from 'vue';

/**
 * Универсальное текстовое поле с подписью, подсказкой и сообщением об ошибке.
 * Поддерживает v-model через событие update:modelValue.
 */
withDefaults(
  defineProps<{
    modelValue: string | number | null | undefined;
    label: string;
    type?: 'text' | 'number' | 'date' | 'month';
    placeholder?: string;
    error?: string | null;
    hint?: string | null;
    disabled?: boolean;
    required?: boolean;
    min?: number;
    max?: number;
    step?: number | string;
  }>(),
  {
    type: 'text',
    placeholder: '',
    error: null,
    hint: null,
    disabled: false,
    required: false,
    min: undefined,
    max: undefined,
    step: undefined,
  },
);

const emit = defineEmits<{
  'update:modelValue': [value: string];
  blur: [];
}>();

// useId даёт стабильный идентификатор, чтобы <label for> работал без ручных id в каждом экране.
const generatedId = useId();
const inputId = computed(() => `field-${generatedId}`);
const errorId = computed(() => `${inputId.value}-error`);

function onInput(event: Event): void {
  emit('update:modelValue', (event.target as HTMLInputElement).value);
}
</script>

<template>
  <div class="field">
    <label class="field__label" :for="inputId">
      {{ label }}
      <span v-if="required" class="field__required" aria-hidden="true">*</span>
    </label>

    <input
      :id="inputId"
      class="field__control"
      :class="{ 'field__control--invalid': error }"
      :type="type"
      :value="modelValue ?? ''"
      :placeholder="placeholder"
      :disabled="disabled"
      :required="required"
      :min="min"
      :max="max"
      :step="step"
      :aria-invalid="Boolean(error)"
      :aria-describedby="error ? errorId : undefined"
      @input="onInput"
      @blur="emit('blur')"
    />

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
