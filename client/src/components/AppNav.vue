<script setup lang="ts">
import { RouterLink } from 'vue-router';

/** Основная навигация приложения; активный раздел подсвечивается RouterLink. */
defineProps<{
  items: Array<{ label: string; to: string }>;
}>();
</script>

<template>
  <nav class="nav" aria-label="Основная навигация">
    <RouterLink v-for="item in items" :key="item.to" class="nav__link" :to="item.to">
      {{ item.label }}
    </RouterLink>
  </nav>
</template>

<style scoped>
.nav {
  display: flex;
  flex-wrap: wrap;
  gap: var(--space-1);
}

.nav__link {
  padding: var(--space-2) var(--space-3);
  border-radius: var(--radius-sm);
  color: var(--color-text);
  text-decoration: none;
  font-size: 0.95rem;
}

.nav__link:hover {
  background: var(--color-bg);
}

/* RouterLink сам добавляет этот класс для активного маршрута. */
.nav__link.router-link-active {
  background: var(--color-primary);
  color: var(--color-on-primary);
}

@media (max-width: 720px) {
  .nav {
    flex-wrap: nowrap;
    overflow-x: auto;
    padding-bottom: var(--space-1);
  }

  .nav__link {
    white-space: nowrap;
  }
}
</style>
