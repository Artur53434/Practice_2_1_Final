<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue';
import { normalizeApiError, type ApiError } from '@/api/http';
import BaseCheckbox from '@/components/BaseCheckbox.vue';
import BaseInput from '@/components/BaseInput.vue';
import BaseModal from '@/components/BaseModal.vue';
import BaseSelect from '@/components/BaseSelect.vue';
import ConfirmDialog from '@/components/ConfirmDialog.vue';
import DataTable from '@/components/DataTable.vue';
import ProblemAlert from '@/components/ProblemAlert.vue';
import { useCategoriesStore } from '@/stores/categories';
import { useExpenseItemsStore } from '@/stores/expenseItems';
import { useNotificationsStore } from '@/stores/notifications';
import type { ExpenseItem, ExpenseItemRequest } from '@/types/models';
import { validateExpenseItemForm, type FieldErrors } from '@/utils/validation';

const expenseItemsStore = useExpenseItemsStore();
const categoriesStore = useCategoriesStore();
const notifications = useNotificationsStore();

/** Описание колонок таблицы статей расходов. */
const columns = [
  { key: 'name', label: 'Название' },
  { key: 'categoryName', label: 'Категория' },
  { key: 'isActive', label: 'Активна', align: 'center' as const },
];

const selectedCategoryId = ref<string>('');
const includeInactive = ref(expenseItemsStore.includeInactive);
const formOpen = ref(false);
const editingId = ref<string | null>(null);
const form = ref<ExpenseItemRequest>({ name: '', categoryId: '', isActive: true });
const fieldErrors = ref<FieldErrors>({});
const problem = ref<ApiError | null>(null);
const submitting = ref(false);
const confirmTarget = ref<ExpenseItem | null>(null);
const deleting = ref(false);

const isEditing = computed<boolean>(() => editingId.value !== null);
const confirmOpen = computed<boolean>(() => confirmTarget.value !== null);
const confirmMessage = computed<string>(() =>
  confirmTarget.value === null
    ? ''
    : `Удалить статью «${confirmTarget.value.name}»? Действие необратимо.`,
);

/**
 * Категория влияет на бюджетирование, но не на возможность выбора статьи,
 * поэтому в списке доступны все категории; неактивные помечаются подписью.
 */
const categoryOptions = computed<Array<{ value: string; label: string }>>(() =>
  categoriesStore.items.map((category) => ({
    value: category.id,
    label: category.isActive ? category.name : `${category.name} (неактивна)`,
  })),
);

/** Вариант «все категории» для фильтра списка. */
const categoryFilterOptions = computed<Array<{ value: string; label: string }>>(() => [
  { value: '', label: 'Все категории' },
  ...categoryOptions.value,
]);

/** Запись строки таблицы как статья расхода. */
function asExpenseItem(row: unknown): ExpenseItem {
  return row as ExpenseItem;
}

/** Текст признака активности строки. */
function activityText(row: unknown): string {
  return asExpenseItem(row).isActive ? 'Активна' : 'Неактивна';
}

/** Приглушение неактивных строк. */
function rowClassOf(row: unknown): string | undefined {
  return asExpenseItem(row).isActive ? undefined : 'row--inactive';
}

function openCreate(): void {
  editingId.value = null;
  form.value = { name: '', categoryId: selectedCategoryId.value, isActive: true };
  fieldErrors.value = {};
  problem.value = null;
  formOpen.value = true;
}

function openEdit(item: ExpenseItem): void {
  editingId.value = item.id;
  form.value = { name: item.name, categoryId: item.categoryId, isActive: item.isActive };
  fieldErrors.value = {};
  problem.value = null;
  formOpen.value = true;
}

/** Переносит серверные ошибки полей (PascalCase) на ключи формы (camelCase). */
function applyServerFieldErrors(apiError: ApiError): void {
  const entries = Object.entries(apiError.fieldErrors);

  if (entries.length === 0) {
    return;
  }

  const mapped: FieldErrors = {};

  for (const [field, messages] of entries) {
    const localField = field.charAt(0).toLowerCase() + field.slice(1);
    mapped[localField] = messages.join(' ');
  }

  fieldErrors.value = mapped;
}

async function submit(): Promise<void> {
  fieldErrors.value = validateExpenseItemForm(form.value);

  if (Object.keys(fieldErrors.value).length > 0) {
    return;
  }

  submitting.value = true;
  problem.value = null;

  try {
    if (editingId.value === null) {
      await expenseItemsStore.create({ ...form.value });
      notifications.push('success', 'Статья расходов создана.');
    } else {
      await expenseItemsStore.update(editingId.value, { ...form.value });
      notifications.push('success', 'Статья расходов изменена.');
    }

    formOpen.value = false;
  } catch (caught) {
    const apiError = normalizeApiError(caught);
    problem.value = apiError;
    applyServerFieldErrors(apiError);
  } finally {
    submitting.value = false;
  }
}

function askDelete(item: ExpenseItem): void {
  problem.value = null;
  confirmTarget.value = item;
}

async function confirmDelete(): Promise<void> {
  const target = confirmTarget.value;

  if (target === null) {
    return;
  }

  deleting.value = true;

  try {
    await expenseItemsStore.remove(target.id);
    notifications.push('success', `Статья «${target.name}» удалена.`);
  } catch (caught) {
    // 409: по статье есть транзакции — строка остаётся, пользователь видит причину.
    problem.value = normalizeApiError(caught);
  } finally {
    confirmTarget.value = null;
    deleting.value = false;
  }
}

onMounted(() => {
  void categoriesStore.ensureLoaded().catch(() => undefined);
  void expenseItemsStore.fetchAll({ includeInactive: includeInactive.value }).catch(() => undefined);
});

watch(selectedCategoryId, () => {
  void expenseItemsStore
    .fetchAll({ categoryId: selectedCategoryId.value === '' ? null : selectedCategoryId.value })
    .catch(() => undefined);
});

watch(includeInactive, () => {
  void expenseItemsStore.fetchAll({ includeInactive: includeInactive.value }).catch(() => undefined);
});
</script>

<template>
  <section class="card">
    <header class="page-header">
      <h2>Статьи расходов</h2>
      <button class="btn btn--primary" type="button" @click="openCreate">Добавить статью</button>
    </header>

    <div class="filters">
      <BaseSelect v-model="selectedCategoryId" label="Категория" :options="categoryFilterOptions" />
      <BaseCheckbox v-model="includeInactive" label="Показывать неактивные статьи" />
    </div>

    <ProblemAlert :error="problem" @dismiss="problem = null" />

    <DataTable
      :columns="columns"
      :rows="expenseItemsStore.items"
      row-key="id"
      :loading="expenseItemsStore.isLoading"
      :row-class="rowClassOf"
      empty-text="Статей расходов пока нет"
      empty-description="Создайте статью, чтобы относить к ней транзакции."
    >
      <template #cell="{ column, row }">
        <template v-if="column.key === 'isActive'">
          <span class="badge" :class="asExpenseItem(row).isActive ? 'badge--on' : 'badge--off'">
            {{ activityText(row) }}
          </span>
        </template>
        <template v-else-if="column.key === 'categoryName'">{{ asExpenseItem(row).categoryName }}</template>
        <template v-else>{{ asExpenseItem(row).name }}</template>
      </template>

      <template #row-actions="{ row }">
        <div class="row-actions">
          <button class="btn btn--link" type="button" @click="openEdit(asExpenseItem(row))">Изменить</button>
          <button class="btn btn--link btn--link-danger" type="button" @click="askDelete(asExpenseItem(row))">
            Удалить
          </button>
        </div>
      </template>
    </DataTable>
  </section>

  <BaseModal
    :open="formOpen"
    :title="isEditing ? 'Изменение статьи расходов' : 'Новая статья расходов'"
    :busy="submitting"
    @close="formOpen = false"
  >
    <form @submit.prevent="submit">
      <BaseInput
        v-model="form.name"
        label="Название"
        placeholder="Например, Обед в столовой"
        required
        :error="fieldErrors['name'] ?? null"
      />

      <BaseSelect
        v-model="form.categoryId"
        label="Категория"
        :options="categoryOptions"
        placeholder="Выберите категорию"
        required
        :error="fieldErrors['categoryId'] ?? null"
      />

      <BaseCheckbox
        v-model="form.isActive"
        label="Статья активна"
        hint="Только активную статью можно выбрать при создании транзакции."
      />
    </form>

    <template #footer>
      <button class="btn" type="button" :disabled="submitting" @click="formOpen = false">Отмена</button>
      <button class="btn btn--primary" type="button" :disabled="submitting" @click="submit">
        {{ submitting ? 'Сохранение…' : 'Сохранить' }}
      </button>
    </template>
  </BaseModal>

  <ConfirmDialog
    :open="confirmOpen"
    title="Удаление статьи расходов"
    :message="confirmMessage"
    :busy="deleting"
    @confirm="confirmDelete"
    @cancel="confirmTarget = null"
  />
</template>

<style scoped>
.page-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: var(--space-3);
  margin-bottom: var(--space-3);
}

.page-header h2 {
  margin: 0;
}

.filters {
  display: flex;
  flex-wrap: wrap;
  align-items: flex-start;
  gap: var(--space-4);
}

.filters > :deep(.field) {
  min-width: 240px;
}

.row-actions {
  display: inline-flex;
  gap: var(--space-1);
}

.badge {
  display: inline-block;
  padding: 2px var(--space-2);
  border-radius: var(--radius-sm);
  font-size: 0.8rem;
}

.badge--on {
  background: var(--color-sticker-green-bg);
  color: var(--color-sticker-green-fg);
}

.badge--off {
  background: var(--color-bg);
  color: var(--color-text-muted);
}
</style>
