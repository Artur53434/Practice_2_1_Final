import { describe, expect, it } from 'vitest';
import {
  COMMENT_MAX_LENGTH,
  NAME_MAX_LENGTH,
  validateAmount,
  validateBudget,
  validateCategoryForm,
  validateComment,
  validateExpenseItemForm,
  validateRequiredText,
  validateTransactionForm,
} from '@/utils/validation';

describe('validateRequiredText', () => {
  it('rejects empty and whitespace-only values', () => {
    expect(validateRequiredText('', NAME_MAX_LENGTH, 'Название')).not.toBeNull();
    expect(validateRequiredText('   ', NAME_MAX_LENGTH, 'Название')).not.toBeNull();
  });

  it('accepts exactly the maximum length', () => {
    expect(validateRequiredText('а'.repeat(NAME_MAX_LENGTH), NAME_MAX_LENGTH, 'Название')).toBeNull();
  });

  it('rejects one character above the maximum length', () => {
    expect(validateRequiredText('а'.repeat(NAME_MAX_LENGTH + 1), NAME_MAX_LENGTH, 'Название')).not.toBeNull();
  });
});

describe('validateBudget', () => {
  it('accepts zero as an unset budget', () => {
    expect(validateBudget(0)).toBeNull();
  });

  it('rejects a negative budget', () => {
    expect(validateBudget(-1)).not.toBeNull();
  });

  it('rejects more than two decimals', () => {
    expect(validateBudget(10.005)).not.toBeNull();
  });
});

describe('validateAmount', () => {
  it('rejects zero and negative amounts', () => {
    expect(validateAmount(0)).not.toBeNull();
    expect(validateAmount(-100)).not.toBeNull();
  });

  it('rejects more than two decimals', () => {
    expect(validateAmount(10.005)).not.toBeNull();
  });

  it('accepts the daily limit itself', () => {
    expect(validateAmount(1_000_000)).toBeNull();
  });

  it('rejects an amount above the daily limit', () => {
    expect(validateAmount(1_000_001)).not.toBeNull();
  });

  it('accepts a valid amount', () => {
    expect(validateAmount(649.9)).toBeNull();
  });
});

describe('validateComment', () => {
  it('accepts exactly the maximum length', () => {
    expect(validateComment('а'.repeat(COMMENT_MAX_LENGTH))).toBeNull();
  });

  it('rejects one character above the maximum length', () => {
    expect(validateComment('а'.repeat(COMMENT_MAX_LENGTH + 1))).not.toBeNull();
  });

  it('accepts an empty comment', () => {
    expect(validateComment('')).toBeNull();
  });
});

describe('validateCategoryForm', () => {
  it('returns no errors for a valid form', () => {
    expect(validateCategoryForm({ name: 'Продукты', monthlyBudget: 25_000, isActive: true })).toEqual({});
  });

  it('reports an empty name', () => {
    const errors = validateCategoryForm({ name: '', monthlyBudget: 0, isActive: true });

    expect(errors['name']).toBeDefined();
  });
});

describe('validateExpenseItemForm', () => {
  it('reports a missing category id', () => {
    const errors = validateExpenseItemForm({ name: 'Обед', categoryId: '', isActive: true });

    expect(errors['categoryId']).toBeDefined();
  });
});

describe('validateTransactionForm', () => {
  it('reports a missing expense item id', () => {
    const errors = validateTransactionForm({
      date: '2025-03-07',
      amount: 100,
      comment: '',
      expenseItemId: '',
    });

    expect(errors['expenseItemId']).toBeDefined();
  });

  it('reports a malformed date', () => {
    const errors = validateTransactionForm({
      date: '07.03.2025',
      amount: 100,
      comment: '',
      expenseItemId: 'c2b7d4e0-1111-4222-8333-444455556666',
    });

    expect(errors['date']).toBeDefined();
  });

  it('returns no errors for a valid form', () => {
    const errors = validateTransactionForm({
      date: '2025-03-07',
      amount: 649.9,
      comment: 'Обед',
      expenseItemId: 'c2b7d4e0-1111-4222-8333-444455556666',
    });

    expect(errors).toEqual({});
  });
});
