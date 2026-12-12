<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue';
import { normalizeApiError, type ApiError } from '@/api/http';
import BaseCheckbox from '@/components/BaseCheckbox.vue';
import BaseInput from '@/components/BaseInput.vue';
import BaseModal from '@/components/BaseModal.vue';
import ConfirmDialog from '@/components/ConfirmDialog.vue';
import DataTable from '@/components/DataTable.vue';
import ProblemAlert from '@/components/ProblemAlert.vue';
import { useCategoriesStore } from '@/stores/categories';
import { useNotificationsStore } from '@/stores/notifications';
import type { Category, CreateCategoryRequest } from '@/types/models';
import { formatRub, parseAmount } from '@/utils/money';
import { validateCategoryForm, type FieldErrors } from '@/utils/validation';

const categoriesStore = useCategoriesStore();
const notifications = useNotificationsStore();

/** Описание колонок таблицы категорий. */
const columns = [
  { key: 'name', label: 'Название' },
  { key: 'monthlyBudget', label: 'Месячный бюджет', align: 'right' as const },
  { key: 'isActive', label: 'Активна', align: 'center' as const },
];

const includeInactive = ref(categoriesStore.includeInactive);
const formOpen = ref(false);
const editingId = ref<string | null>(null);
const form = ref<CreateCategoryRequest>({ name: '', monthlyBudget: 0, isActive: true });
/** Бюджет вводится строкой, чтобы не терять запятую и промежуточный ввод пользователя.
 *  Пустая строка — поле не заполнено: пользователь не должен стирать ноль перед вводом. */
const budgetInput = ref('');
const fieldErrors = ref<FieldErrors>({});
const problem = ref<ApiError | null>(null);
const submitting = ref(false);
const confirmTarget = ref<Category | null>(null);
const deleting = ref(false);

const isEditing = computed<boolean>(() => editingId.value !== null);
const confirmOpen = computed<boolean>(() => confirmTarget.value !== null);
const confirmMessage = computed<string>(() =>
  confirmTarget.value === null
    ? ''
    : `Удалить категорию «${confirmTarget.value.name}»? Действие необратимо.`,
);

/** Приводит строку таблицы к типу категории. */
function asCategory(row: unknown): Category {
  return row as Category;
}

/** Бюджет строки в денежном формате. */
function formatBudget(row: unknown): string {
  return formatRub(asCategory(row).monthlyBudget);
}

/** Текст признака активности строки. */
function activityText(row: unknown): string {
  return asCategory(row).isActive ? 'Активна' : 'Неактивна';
}

/** Подсветка/приглушение неактивных строк. */
function rowClassOf(row: unknown): string | undefined {
  return asCategory(row).isActive ? undefined : 'row--inactive';
}

function openCreate(): void {
  editingId.value = null;
  form.value = { name: '', monthlyBudget: 0, isActive: true };
  budgetInput.value = '';
  fieldErrors.value = {};
  problem.value = null;
  formOpen.value = true;
}

function openEdit(category: Category): void {
  editingId.value = category.id;
  form.value = { name: category.name, monthlyBudget: category.monthlyBudget, isActive: category.isActive };
  budgetInput.value = category.monthlyBudget.toString();
  fieldErrors.value = {};
  problem.value = null;
  formOpen.value = true;
}

function onBudgetInput(value: string): void {
  budgetInput.value = value;
  // Пустое поле трактуется как «бюджет не задан» (0) — это допустимое значение по требованиям.
  form.value.monthlyBudget = parseAmount(value) ?? 0;
}

/** Переносит серверные ошибки полей (PascalCase) на локальные ключи формы (camelCase). */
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
  fieldErrors.value = validateCategoryForm(form.value);

  if (Object.keys(fieldErrors.value).length > 0) {
    return;
  }

  submitting.value = true;
  problem.value = null;

  try {
    if (editingId.value === null) {
      await categoriesStore.create({ ...form.value });
      notifications.push('success', 'Категория создана.');
    } else {
      await categoriesStore.update(editingId.value, { ...form.value });
      notifications.push('success', 'Категория изменена.');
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

function askDelete(category: Category): void {
  problem.value = null;
  confirmTarget.value = category;
}

async function confirmDelete(): Promise<void> {
  const target = confirmTarget.value;

  if (target === null) {
    return;
  }

  deleting.value = true;

  try {
    await categoriesStore.remove(target.id);
    notifications.push('success', `Категория «${target.name}» удалена.`);
  } catch (caught) {
    // 409: у категории есть статьи — строка остаётся в таблице, пользователь видит причину.
    problem.value = normalizeApiError(caught);
  } finally {
    confirmTarget.value = null;
    deleting.value = false;
  }
}

onMounted(() => {
  void categoriesStore.fetchAll(includeInactive.value).catch(() => undefined);
});

watch(includeInactive, () => {
  void categoriesStore.fetchAll(includeInactive.value).catch(() => undefined);
});
</script>

<template>
  <section class="card">
    <header class="page-header">
      <h2>Категории расходов</h2>
      <button class="btn btn--primary" type="button" @click="openCreate">Добавить категорию</button>
    </header>

    <BaseCheckbox v-model="includeInactive" label="Показывать неактивные категории" />

    <ProblemAlert :error="problem" @dismiss="problem = null" />

    <DataTable
      :columns="columns"
      :rows="categoriesStore.items"
      row-key="id"
      :loading="categoriesStore.isLoading"
      :row-class="rowClassOf"
      empty-text="Категорий пока нет"
      empty-description="Добавьте первую категорию расходов, чтобы начать учёт."
    >
      <template #cell="{ column, row }">
        <template v-if="column.key === 'monthlyBudget'">{{ formatBudget(row) }}</template>
        <template v-else-if="column.key === 'isActive'">
          <span class="badge" :class="asCategory(row).isActive ? 'badge--on' : 'badge--off'">
            {{ activityText(row) }}
          </span>
        </template>
        <template v-else>{{ asCategory(row).name }}</template>
      </template>

      <template #row-actions="{ row }">
        <div class="row-actions">
          <button class="btn btn--link" type="button" @click="openEdit(asCategory(row))">Изменить</button>
          <button class="btn btn--link btn--link-danger" type="button" @click="askDelete(asCategory(row))">
            Удалить
          </button>
        </div>
      </template>
    </DataTable>
  </section>

  <BaseModal
    :open="formOpen"
    :title="isEditing ? 'Изменение категории' : 'Новая категория'"
    :busy="submitting"
    @close="formOpen = false"
  >
    <form @submit.prevent="submit">
      <BaseInput
        v-model="form.name"
        label="Название"
        placeholder="Например, Продукты"
        required
        :error="fieldErrors['name'] ?? null"
      />

      <BaseInput
        :model-value="budgetInput"
        label="Месячный бюджет, ₽"
        placeholder="25000"
        hint="Неотрицательное число, не более двух знаков после запятой."
        :error="fieldErrors['monthlyBudget'] ?? null"
        @update:model-value="onBudgetInput"
      />

      <BaseCheckbox v-model="form.isActive" label="Категория активна" />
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
    title="Удаление категории"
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
