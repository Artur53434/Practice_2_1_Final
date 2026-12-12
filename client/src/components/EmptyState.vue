<script setup lang="ts">
/** Пустое состояние списка с необязательным действием в слоте. */
withDefaults(
  defineProps<{
    title?: string;
    description?: string | null;
  }>(),
  {
    title: 'Данных пока нет',
    description: null,
  },
);
</script>

<template>
  <div class="empty">
    <p class="empty__title">{{ title }}</p>
    <p v-if="description" class="empty__description">{{ description }}</p>
    <slot />
  </div>
</template>

<style scoped>
.empty {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: var(--space-2);
  padding: var(--space-6) var(--space-4);
  text-align: center;
  color: var(--color-text-muted);
}

.empty__title {
  margin: 0;
  font-weight: 600;
  color: var(--color-text);
}

.empty__description {
  margin: 0;
  font-size: 0.9rem;
}
</style>
