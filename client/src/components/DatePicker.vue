<script setup lang="ts">
import BaseInput from '@/components/BaseInput.vue';

/** Выбор конкретного дня; значение — строка 'yyyy-MM-dd' без сдвига часового пояса. */
withDefaults(
  defineProps<{
    modelValue: string;
    label?: string;
    disabled?: boolean;
  }>(),
  {
    label: 'Дата',
    disabled: false,
  },
);

const emit = defineEmits<{
  'update:modelValue': [value: string];
}>();
</script>

<template>
  <BaseInput
    :model-value="modelValue"
    type="date"
    :label="label"
    :disabled="disabled"
    @update:model-value="emit('update:modelValue', $event)"
  />
</template>
