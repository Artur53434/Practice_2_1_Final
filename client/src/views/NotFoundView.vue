<script setup lang="ts">
import { RouterLink } from 'vue-router';
</script>

<template>
  <section class="card">
    <h2>Страница не найдена</h2>
    <p class="muted">Запрошенный адрес не существует или был перемещён.</p>

    <div class="actions">
      <RouterLink class="btn btn--primary" to="/">На главную</RouterLink>
      <RouterLink class="btn" to="/transactions">К списку транзакций</RouterLink>
    </div>
  </section>
</template>

<style scoped>
.actions {
  display: flex;
  flex-wrap: wrap;
  gap: var(--space-2);
}
</style>
