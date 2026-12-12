<script setup lang="ts">
import BaseModal from '@/components/BaseModal.vue';

/** Диалог подтверждения необратимого действия (удаления). */
withDefaults(
  defineProps<{
    open: boolean;
    title: string;
    message: string;
    confirmLabel?: string;
    busy?: boolean;
  }>(),
  {
    confirmLabel: 'Удалить',
    busy: false,
  },
);

const emit = defineEmits<{
  confirm: [];
  cancel: [];
}>();
</script>

<template>
  <BaseModal :open="open" :title="title" :busy="busy" @close="emit('cancel')">
    <p>{{ message }}</p>

    <template #footer>
      <button class="btn" type="button" :disabled="busy" @click="emit('cancel')">Отмена</button>
      <button class="btn btn--danger" type="button" :disabled="busy" @click="emit('confirm')">
        {{ busy ? 'Удаление…' : confirmLabel }}
      </button>
    </template>
  </BaseModal>
</template>
