import { describe, expect, it } from 'vitest';
import { formatRub, parseAmount } from '@/utils/money';

describe('parseAmount', () => {
  it('accepts a comma decimal separator with group spaces', () => {
    expect(parseAmount('1 234,56')).toBe(1234.56);
  });

  it('accepts a dot decimal separator', () => {
    expect(parseAmount('1234.56')).toBe(1234.56);
  });

  it('rounds to two decimals', () => {
    expect(parseAmount('10.005')).toBe(10.01);
  });

  it('returns null for empty input', () => {
    expect(parseAmount('')).toBeNull();
  });

  it('returns null for non-numeric input', () => {
    expect(parseAmount('двенадцать')).toBeNull();
  });

  it('returns null for negative input', () => {
    expect(parseAmount('-5')).toBeNull();
  });
});

describe('formatRub', () => {
  it('renders the ruble currency sign', () => {
    expect(formatRub(1234.5)).toContain('₽');
  });

  it('keeps two decimal places', () => {
    expect(formatRub(1234.5)).toContain('50');
  });

  it('formats zero without throwing', () => {
    expect(formatRub(0)).toContain('₽');
  });
});
