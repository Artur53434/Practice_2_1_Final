<script setup lang="ts">
import { computed } from 'vue';
import { RouterView, useRoute } from 'vue-router';
import AppShell from '@/components/AppShell.vue';

const route = useRoute();

/** Заголовок страницы берётся из мета-данных маршрута. */
const pageTitle = computed<string>(() => (route.meta['title'] as string | undefined) ?? 'Личные финансы');
</script>

<template>
  <AppShell :title="pageTitle">
    <RouterView />
  </AppShell>
</template>
