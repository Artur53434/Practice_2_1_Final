import { createPinia } from 'pinia';
import { createApp } from 'vue';
import App from '@/App.vue';
import { applyTheme } from '@/composables/useTheme';
import { router } from '@/router';
import '@/styles/tokens.css';
import '@/styles/base.css';
import '@/styles/components.css';

// Тема применяется до монтирования, чтобы первый кадр уже был в нужной палитре.
applyTheme();

createApp(App).use(createPinia()).use(router).mount('#app');
