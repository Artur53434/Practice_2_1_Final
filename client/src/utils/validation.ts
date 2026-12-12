/**
 * Клиентская валидация форм.
 *
 * Это только UX: сервер остаётся единственным источником истины и повторно проверяет
 * все правила, возвращая ValidationProblemDetails (400) и ProblemDetails (409).
 */
import type { CreateCategoryRequest, ExpenseItemRequest, TransactionRequest } from '@/types/models';

/** Максимальная длина названия категории или статьи расхода. */
export const NAME_MAX_LENGTH = 100;
/** Максимальная длина комментария транзакции. */
export const COMMENT_MAX_LENGTH = 200;
/** Техническое ограничение суммы трат за один день, ₽ (мягкая подсказка на клиенте). */
export const AMOUNT_MAX = 1_000_000;
/** Допустимое количество знаков после запятой у денежных сумм. */
export const AMOUNT_DECIMALS = 2;

/** Ошибки по именам полей; пустой объект означает, что форма валидна. */
export type FieldErrors = Record<string, string>;

/** Проверяет сумму на «лишние» знаки после запятой. */
function hasTooManyDecimals(value: number): boolean {
  return Number(value.toFixed(AMOUNT_DECIMALS)) !== value;
}

/** Проверяет обязательный текст с ограничением длины; возвращает сообщение или null. */
export function validateRequiredText(value: string, maxLength: number, label: string): string | null {
  const trimmed = value.trim();

  if (trimmed.length === 0) {
    return `${label}: поле обязательно для заполнения.`;
  }

  if (trimmed.length > maxLength) {
    return `${label}: не более ${maxLength} символов.`;
  }

  return null;
}

/** Проверяет месячный бюджет категории: обязателен, не отрицателен, не более 2 знаков. */
export function validateBudget(value: number | null): string | null {
  if (value === null || Number.isNaN(value)) {
    return 'Месячный бюджет: укажите число.';
  }

  if (value < 0) {
    return 'Месячный бюджет не может быть отрицательным.';
  }

  if (hasTooManyDecimals(value)) {
    return `Месячный бюджет: не более ${AMOUNT_DECIMALS} знаков после запятой.`;
  }

  return null;
}

/** Проверяет сумму транзакции: обязательна, положительна, не более 2 знаков, в пределах лимита. */
export function validateAmount(value: number | null): string | null {
  if (value === null || Number.isNaN(value)) {
    return 'Сумма: укажите число.';
  }

  if (value <= 0) {
    return 'Сумма должна быть положительной.';
  }

  if (hasTooManyDecimals(value)) {
    return `Сумма: не более ${AMOUNT_DECIMALS} знаков после запятой.`;
  }

  if (value > AMOUNT_MAX) {
    return `Сумма не может превышать ${AMOUNT_MAX.toLocaleString('ru-RU')} ₽.`;
  }

  return null;
}

/** Проверяет комментарий: необязателен, но не длиннее COMMENT_MAX_LENGTH. */
export function validateComment(value: string): string | null {
  if (value.trim().length > COMMENT_MAX_LENGTH) {
    return `Комментарий: не более ${COMMENT_MAX_LENGTH} символов.`;
  }

  return null;
}

/** Проверяет форму категории. */
export function validateCategoryForm(form: CreateCategoryRequest): FieldErrors {
  const errors: FieldErrors = {};

  const nameError = validateRequiredText(form.name, NAME_MAX_LENGTH, 'Название');
  if (nameError !== null) {
    errors['name'] = nameError;
  }

  const budgetError = validateBudget(form.monthlyBudget);
  if (budgetError !== null) {
    errors['monthlyBudget'] = budgetError;
  }

  return errors;
}

/** Проверяет форму статьи расходов. */
export function validateExpenseItemForm(form: ExpenseItemRequest): FieldErrors {
  const errors: FieldErrors = {};

  const nameError = validateRequiredText(form.name, NAME_MAX_LENGTH, 'Название');
  if (nameError !== null) {
    errors['name'] = nameError;
  }

  if (form.categoryId.trim().length === 0) {
    errors['categoryId'] = 'Выберите категорию статьи расхода.';
  }

  return errors;
}

/** Проверяет форму транзакции. */
export function validateTransactionForm(form: TransactionRequest): FieldErrors {
  const errors: FieldErrors = {};

  if (!/^\d{4}-\d{2}-\d{2}$/.test(form.date)) {
    errors['date'] = 'Укажите дату транзакции.';
  }

  const amountError = validateAmount(form.amount);
  if (amountError !== null) {
    errors['amount'] = amountError;
  }

  const commentError = validateComment(form.comment ?? '');
  if (commentError !== null) {
    errors['comment'] = commentError;
  }

  if (form.expenseItemId.trim().length === 0) {
    errors['expenseItemId'] = 'Выберите статью расхода.';
  }

  return errors;
}
