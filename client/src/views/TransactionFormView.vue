<script setup lang="ts">
import { computed, onMounted, ref } from 'vue';
import { RouterLink, useRouter } from 'vue-router';
import { normalizeApiError, type ApiError } from '@/api/http';
import BaseInput from '@/components/BaseInput.vue';
import BaseSelect from '@/components/BaseSelect.vue';
import DatePicker from '@/components/DatePicker.vue';
import ProblemAlert from '@/components/ProblemAlert.vue';
import { useExpenseItemsStore } from '@/stores/expenseItems';
import { useNotificationsStore } from '@/stores/notifications';
import { useTransactionsStore } from '@/stores/transactions';
import type { ExpenseItem, Transaction, TransactionRequest } from '@/types/models';
import { todayApiDate } from '@/utils/date';
import { parseAmount } from '@/utils/money';
import { validateTransactionForm, type FieldErrors } from '@/utils/validation';

const props = defineProps<{
  /** Идентификатор редактируемой транзакции; отсутствует в режиме создания. */
  id?: string;
}>();

const router = useRouter();
const transactionsStore = useTransactionsStore();
const expenseItemsStore = useExpenseItemsStore();
const notifications = useNotificationsStore();

const isEdit = computed<boolean>(() => typeof props.id === 'string' && props.id.length > 0);
const form = ref<TransactionRequest>({ date: todayApiDate(), amount: 0, comment: '', expenseItemId: '' });
/** Сумма вводится строкой, чтобы не терять запятую и промежуточный ввод.
 *  Пустая строка — поле не заполнено: ноль в поле заставлял бы стирать его вручную. */
const amountInput = ref('');
const loadedTransaction = ref<Transaction | null>(null);
const loadedItem = ref<ExpenseItem | null>(null);
const fieldErrors = ref<FieldErrors>({});
const problem = ref<ApiError | null>(null);
const submitting = ref(false);
const isLoading = ref(false);

/**
 * Признак «замороженной» транзакции: её статья стала неактивной, поэтому
 * менять статью запрещено (сервер вернёт 409). Остальные поля редактируемы.
 */
const isItemFrozen = computed<boolean>(
  () => isEdit.value && loadedItem.value !== null && !loadedItem.value.isActive,
);

/** Есть ли вообще активные статьи: без них создать транзакцию нельзя. */
const hasActiveItems = computed<boolean>(() => expenseItemsStore.activeItems.length > 0);

/**
 * Варианты выбора статьи: только активные, плюс текущая статья транзакции,
 * даже если она неактивна — иначе селект не смог бы показать её название.
 */
const itemOptions = computed<Array<{ value: string; label: string }>>(() => {
  const options = expenseItemsStore.activeItems.map((item) => ({
    value: item.id,
    label: `${item.name} — ${item.categoryName}`,
  }));

  const current = loadedItem.value;

  if (current !== null && !current.isActive) {
    options.unshift({ value: current.id, label: `${current.name} — ${current.categoryName} (неактивна)` });
  }

  return options;
});

function onAmountInput(value: string): void {
  amountInput.value = value;
  // NaN вместо 0: пустое поле — это «сумма не указана», и валидатор скажет именно это,
  // а не «сумма должна быть положительной», что звучит как ошибка уже введённого значения.
  form.value.amount = parseAmount(value) ?? Number.NaN;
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
  fieldErrors.value = validateTransactionForm(form.value);

  if (Object.keys(fieldErrors.value).length > 0) {
    return;
  }

  submitting.value = true;
  problem.value = null;

  try {
    const request: TransactionRequest = {
      date: form.value.date,
      amount: form.value.amount,
      comment: form.value.comment?.trim() ? form.value.comment.trim() : null,
      expenseItemId: form.value.expenseItemId,
    };

    if (isEdit.value && typeof props.id === 'string') {
      await transactionsStore.update(props.id, request);
      notifications.push('success', 'Транзакция изменена.');
    } else {
      await transactionsStore.create(request);
      notifications.push('success', 'Транзакция создана.');
    }

    await router.push({ name: 'transactions' });
  } catch (caught) {
    // 409: превышение дневного лимита, неактивная статья или попытка сменить
    // статью «замороженной» транзакции — показываем текст сервера.
    const apiError = normalizeApiError(caught);
    problem.value = apiError;
    applyServerFieldErrors(apiError);
  } finally {
    submitting.value = false;
  }
}

onMounted(() => {
  isLoading.value = true;

  void (async () => {
    try {
      // includeInactive обязателен: нужно знать признак активности статьи транзакции.
      await expenseItemsStore.fetchAll({ includeInactive: true });

      if (!isEdit.value || typeof props.id !== 'string') {
        return;
      }

      const transaction = await transactionsStore.ensureItem(props.id);
      loadedTransaction.value = transaction;
      form.value = {
        date: transaction.date,
        amount: transaction.amount,
        comment: transaction.comment ?? '',
        expenseItemId: transaction.expenseItemId,
      };
      amountInput.value = transaction.amount.toString();
      loadedItem.value = await expenseItemsStore.ensureItem(transaction.expenseItemId);
    } catch (caught) {
      problem.value = normalizeApiError(caught);
    } finally {
      isLoading.value = false;
    }
  })();
});
</script>

<template>
  <section class="card">
    <header class="page-header">
      <h2>{{ isEdit ? 'Редактирование транзакции' : 'Новая транзакция' }}</h2>
      <button class="btn" type="button" @click="router.push({ name: 'transactions' })">К списку</button>
    </header>

    <ProblemAlert :error="problem" @dismiss="problem = null" />

    <p v-if="isLoading" class="muted">Загрузка…</p>

    <template v-else>
      <p v-if="!hasActiveItems && !isEdit" class="hint">
        Нет активных статей расходов.
        <RouterLink to="/expense-items">Создайте активную статью</RouterLink>, чтобы добавить транзакцию.
      </p>

      <form class="form" @submit.prevent="submit">
        <DatePicker v-model="form.date" label="Дата транзакции" />

        <BaseInput
          :model-value="amountInput"
          label="Сумма, ₽"
          placeholder="649.90"
          required
          :error="fieldErrors['amount'] ?? null"
          @update:model-value="onAmountInput"
        />

        <BaseInput
          v-model="form.comment"
          label="Комментарий"
          placeholder="Например, обед в столовой"
          hint="Необязательное поле, не более 200 символов."
          :error="fieldErrors['comment'] ?? null"
        />

        <BaseSelect
          v-model="form.expenseItemId"
          label="Статья расхода"
          :options="itemOptions"
          placeholder="Выберите статью"
          required
          :disabled="isItemFrozen"
          :hint="isItemFrozen ? 'Статья деактивирована, изменение запрещено — остальные поля можно редактировать.' : null"
          :error="fieldErrors['expenseItemId'] ?? null"
        />

        <p class="hint">
          Дневной лимит — 1 000 000 ₽. Если сумма всех трат за день превысит лимит, сервер отклонит операцию.
        </p>

        <div class="form__actions">
          <button class="btn" type="button" :disabled="submitting" @click="router.push({ name: 'transactions' })">
            Отмена
          </button>
          <button class="btn btn--primary" type="submit" :disabled="submitting">
            {{ submitting ? 'Сохранение…' : 'Сохранить' }}
          </button>
        </div>
      </form>
    </template>
  </section>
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

.form {
  max-width: 480px;
}

.form__actions {
  display: flex;
  justify-content: flex-end;
  gap: var(--space-2);
}

.hint {
  margin: 0 0 var(--space-3);
  color: var(--color-text-muted);
  font-size: 0.9rem;
}
</style>
