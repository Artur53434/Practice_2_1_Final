import { createRouter, createWebHistory, type RouteRecordRaw } from 'vue-router';

/**
 * Маршруты приложения. Экраны загружаются лениво, чтобы стартовый бандл
 * дашборда не тянул код остальных разделов.
 */
const routes: RouteRecordRaw[] = [
  {
    path: '/',
    name: 'dashboard',
    component: () => import('@/views/DashboardView.vue'),
    meta: { title: 'Обзор' },
  },
  {
    path: '/categories',
    name: 'categories',
    component: () => import('@/views/CategoriesView.vue'),
    meta: { title: 'Категории' },
  },
  {
    path: '/expense-items',
    name: 'expense-items',
    component: () => import('@/views/ExpenseItemsView.vue'),
    meta: { title: 'Статьи расходов' },
  },
  {
    path: '/transactions',
    name: 'transactions',
    component: () => import('@/views/TransactionsView.vue'),
    meta: { title: 'Транзакции' },
  },
  {
    path: '/transactions/new',
    name: 'transaction-create',
    component: () => import('@/views/TransactionFormView.vue'),
    meta: { title: 'Новая транзакция' },
  },
  {
    // Идентификаторы на сервере — Guid, поэтому в пути не число, а 36-символьная строка.
    path: '/transactions/:id([0-9a-fA-F-]{36})/edit',
    name: 'transaction-edit',
    component: () => import('@/views/TransactionFormView.vue'),
    props: true,
    meta: { title: 'Редактирование транзакции' },
  },
  {
    path: '/budget',
    name: 'budget',
    component: () => import('@/views/MonthlyBudgetView.vue'),
    meta: { title: 'Бюджет месяца' },
  },
  {
    path: '/help',
    name: 'help',
    component: () => import('@/views/HelpView.vue'),
    meta: { title: 'Справка' },
  },
  {
    path: '/:pathMatch(.*)*',
    name: 'not-found',
    component: () => import('@/views/NotFoundView.vue'),
    meta: { title: 'Страница не найдена' },
  },
];

/** Единственный экземпляр роутера приложения. */
export const router = createRouter({
  history: createWebHistory(),
  routes,
  scrollBehavior: () => ({ top: 0 }),
});

router.afterEach((to) => {
  const title = to.meta['title'] as string | undefined;
  document.title = title ? `${title} — Личные финансы` : 'Личные финансы';
});
