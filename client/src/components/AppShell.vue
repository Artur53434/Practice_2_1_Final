<script setup lang="ts">
import { computed } from 'vue';
import AppNav from '@/components/AppNav.vue';
import { useTheme } from '@/composables/useTheme';
import { useNotificationsStore } from '@/stores/notifications';

/**
 * Каркас страницы: шапка с заголовком и навигацией, основная область,
 * а также единый хост уведомлений для всего приложения.
 */
defineProps<{
  title: string;
}>();

const notifications = useNotificationsStore();

// resolved — фактическая тема с учётом системной настройки; toggle переключает её явно.
const { resolved, toggle } = useTheme();
const isDark = computed<boolean>(() => resolved.value === 'dark');
const toggleLabel = computed<string>(() =>
  isDark.value ? 'Включить светлую тему' : 'Включить тёмную тему',
);

const navItems: Array<{ label: string; to: string }> = [
  { label: 'Обзор', to: '/' },
  { label: 'Транзакции', to: '/transactions' },
  { label: 'Бюджет месяца', to: '/budget' },
  { label: 'Категории', to: '/categories' },
  { label: 'Статьи расходов', to: '/expense-items' },
  { label: 'Справка', to: '/help' },
];
</script>

<template>
  <div class="app">
    <header class="app__header">
      <div class="app__bar">
        <h1 class="app__title">{{ title }}</h1>
        <div class="app__actions">
          <slot name="actions" />
          <button
            class="btn theme-toggle"
            type="button"
            :aria-label="toggleLabel"
            :title="toggleLabel"
            :aria-pressed="isDark"
            @click="toggle"
          >
            <span aria-hidden="true">{{ isDark ? '☀' : '🌙' }}</span>
          </button>
        </div>
      </div>
      <AppNav :items="navItems" />
    </header>

    <main class="app__main">
      <slot />
    </main>

    <!-- Единая точка показа уведомлений: доступна любому экрану. -->
    <div class="toasts" aria-live="polite">
      <div
        v-for="notification in notifications.notifications"
        :key="notification.id"
        class="toast"
        :class="`toast--${notification.kind}`"
        role="status"
      >
        <span>{{ notification.message }}</span>
        <button class="toast__close" type="button" aria-label="Закрыть" @click="notifications.dismiss(notification.id)">
          ×
        </button>
      </div>
    </div>
  </div>
</template>

<style scoped>
.app {
  display: flex;
  flex-direction: column;
  min-height: 100vh;
}

.app__header {
  padding: var(--space-3) var(--space-5);
  background: var(--color-surface);
  border-bottom: 1px solid var(--color-border);
}

.app__bar {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  justify-content: space-between;
  gap: var(--space-3);
  margin-bottom: var(--space-2);
}

.app__title {
  margin: 0;
  font-size: 1.25rem;
}

.app__actions {
  display: flex;
  align-items: center;
  gap: var(--space-2);
}

.theme-toggle {
  min-width: 38px;
  justify-content: center;
  padding: var(--space-2);
  font-size: 1rem;
  line-height: 1;
}

.app__main {
  flex: 1;
  width: 100%;
  max-width: 1100px;
  margin: 0 auto;
  padding: var(--space-5);
}

.toasts {
  position: fixed;
  right: var(--space-4);
  bottom: var(--space-4);
  z-index: 200;
  display: flex;
  flex-direction: column;
  gap: var(--space-2);
  max-width: 360px;
}

.toast {
  display: flex;
  align-items: flex-start;
  gap: var(--space-2);
  padding: var(--space-3);
  border: 1px solid var(--color-border);
  border-radius: var(--radius-sm);
  background: var(--color-surface);
  box-shadow: var(--shadow-card);
}

.toast--success {
  border-color: var(--color-success);
}

.toast--error {
  border-color: var(--color-danger);
}

.toast__close {
  margin-left: auto;
  border: none;
  background: transparent;
  font-size: 1.1rem;
  line-height: 1;
  cursor: pointer;
}

@media (max-width: 720px) {
  .app__header {
    padding: var(--space-3);
  }

  .app__main {
    padding: var(--space-3);
  }
}
</style>
