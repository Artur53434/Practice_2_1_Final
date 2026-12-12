/**
 * Работа с датами API.
 *
 * Контракт сервера: date — 'yyyy-MM-dd', month — 'yyyy-MM'.
 * Строки собираются из локальных компонент даты. Использовать toISOString() нельзя:
 * он переводит дату в UTC и «сдвигает» день для пользователей восточнее нулевого меридиана.
 */

/** Дополняет число ведущим нулём до двух знаков. */
function pad(value: number): string {
  return value.toString().padStart(2, '0');
}

/** Форматирует дату как 'yyyy-MM-dd' по локальному времени. */
export function toApiDate(date: Date): string {
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}`;
}

/** Форматирует дату как 'yyyy-MM' по локальному времени. */
export function toApiMonth(date: Date): string {
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}`;
}

/** Сегодняшний день по локальному времени в формате 'yyyy-MM-dd'. */
export function todayApiDate(): string {
  return toApiDate(new Date());
}

/** Текущий месяц по локальному времени в формате 'yyyy-MM'. */
export function thisApiMonth(): string {
  return toApiMonth(new Date());
}

/**
 * Разбирает 'yyyy-MM-dd' в локальную дату на полночь.
 * Для некорректной строки возвращает Invalid Date.
 */
export function parseApiDate(value: string): Date {
  const [yearPart, monthPart, dayPart] = value.split('-');
  const year = Number(yearPart);
  const month = Number(monthPart);
  const day = Number(dayPart);

  if (!Number.isFinite(year) || !Number.isFinite(month) || !Number.isFinite(day)) {
    return new Date(Number.NaN);
  }

  return new Date(year, month - 1, day);
}

/** Преобразует 'yyyy-MM-dd' в 'dd.MM.yyyy'; некорректную строку возвращает как есть. */
export function formatDateRu(value: string): string {
  const parsed = parseApiDate(value);

  if (Number.isNaN(parsed.getTime())) {
    return value;
  }

  return `${pad(parsed.getDate())}.${pad(parsed.getMonth() + 1)}.${parsed.getFullYear()}`;
}

/** Преобразует 'yyyy-MM' в 'март 2025'; некорректную строку возвращает как есть. */
export function formatMonthRu(value: string): string {
  const parsed = parseApiDate(`${value}-01`);

  if (Number.isNaN(parsed.getTime())) {
    return value;
  }

  return new Intl.DateTimeFormat('ru-RU', { month: 'long', year: 'numeric' }).format(parsed);
}
