<script setup lang="ts">
import BaseInput from '@/components/BaseInput.vue';

/** Выбор месяца; значение — строка 'yyyy-MM'. */
withDefaults(
  defineProps<{
    modelValue: string;
    label?: string;
    disabled?: boolean;
  }>(),
  {
    label: 'Месяц',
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
    type="month"
    :label="label"
    :disabled="disabled"
    @update:model-value="emit('update:modelValue', $event)"
  />
</template>
