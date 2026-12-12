<script setup lang="ts">
import { useId } from 'vue';

/** Чекбокс с подписью; используется для признака активности сущностей. */
withDefaults(
  defineProps<{
    modelValue: boolean;
    label: string;
    disabled?: boolean;
    hint?: string | null;
  }>(),
  {
    disabled: false,
    hint: null,
  },
);

const emit = defineEmits<{
  'update:modelValue': [value: boolean];
}>();

const generatedId = useId();

function onChange(event: Event): void {
  emit('update:modelValue', (event.target as HTMLInputElement).checked);
}
</script>

<template>
  <div class="checkbox">
    <label class="checkbox__label" :for="`checkbox-${generatedId}`">
      <input
        :id="`checkbox-${generatedId}`"
        type="checkbox"
        :checked="modelValue"
        :disabled="disabled"
        @change="onChange"
      />
      <span>{{ label }}</span>
    </label>
    <p v-if="hint" class="checkbox__hint">{{ hint }}</p>
  </div>
</template>

<style scoped>
.checkbox {
  margin-bottom: var(--space-3);
}

.checkbox__label {
  display: inline-flex;
  align-items: center;
  gap: var(--space-2);
  cursor: pointer;
}

.checkbox__hint {
  margin: var(--space-1) 0 0;
  color: var(--color-text-muted);
  font-size: 0.85rem;
}
</style>
