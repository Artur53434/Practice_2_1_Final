import { describe, expect, it } from 'vitest';
import { formatDateRu, formatMonthRu, parseApiDate, toApiDate, toApiMonth, todayApiDate } from '@/utils/date';

describe('toApiDate', () => {
  it('formats a local date as yyyy-MM-dd without UTC shift', () => {
    // 00:30 локального времени: toISOString() отдал бы предыдущий день в UTC+ зонах.
    expect(toApiDate(new Date(2025, 0, 1, 0, 30))).toBe('2025-01-01');
  });

  it('keeps the day when local time is 23:59', () => {
    expect(toApiDate(new Date(2025, 11, 31, 23, 59))).toBe('2025-12-31');
  });

  it('zero-pads month and day', () => {
    expect(toApiDate(new Date(2025, 2, 7))).toBe('2025-03-07');
  });
});

describe('toApiMonth', () => {
  it('formats the month as yyyy-MM with zero padding', () => {
    expect(toApiMonth(new Date(2025, 2, 15))).toBe('2025-03');
  });
});

describe('todayApiDate', () => {
  it('matches the local year, month and day of the current date', () => {
    const now = new Date();
    expect(todayApiDate()).toBe(toApiDate(now));
  });
});

describe('parseApiDate', () => {
  it('returns a local midnight date', () => {
    const parsed = parseApiDate('2025-03-07');

    expect(parsed.getFullYear()).toBe(2025);
    expect(parsed.getMonth()).toBe(2);
    expect(parsed.getDate()).toBe(7);
    expect(parsed.getHours()).toBe(0);
    expect(parsed.getMinutes()).toBe(0);
  });

  it('returns an invalid date for malformed input', () => {
    expect(Number.isNaN(parseApiDate('not-a-date').getTime())).toBe(true);
  });
});

describe('formatDateRu', () => {
  it('converts yyyy-MM-dd to dd.MM.yyyy', () => {
    expect(formatDateRu('2025-03-07')).toBe('07.03.2025');
  });

  it('returns the input unchanged when malformed', () => {
    expect(formatDateRu('не дата')).toBe('не дата');
  });
});

describe('formatMonthRu', () => {
  it('renders the month name together with the year', () => {
    const formatted = formatMonthRu('2025-03');

    expect(formatted).toContain('2025');
    expect(formatted.toLowerCase()).toContain('март');
  });
});
