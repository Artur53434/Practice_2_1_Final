/** Работа с денежными суммами: суммы приходят с сервера как decimal -> JSON number. */

/** Форматирует сумму как рубли: '25 000,00 ₽'. */
export function formatRub(value: number): string {
  return new Intl.NumberFormat('ru-RU', {
    style: 'currency',
    currency: 'RUB',
    minimumFractionDigits: 2,
    maximumFractionDigits: 2,
  }).format(value);
}

/**
 * Разбирает ввод пользователя в сумму.
 * Принимает и запятую, и точку как разделитель, игнорирует пробелы-разделители групп.
 * Возвращает null для пустого, нечислового или отрицательного ввода.
 */
export function parseAmount(input: string): number | null {
  const normalized = input.replace(/\s/g, '').replace(',', '.');

  if (normalized === '') {
    return null;
  }

  const value = Number(normalized);

  if (!Number.isFinite(value) || value < 0) {
    return null;
  }

  // Округление до копеек: 10.005 -> 10.01, чтобы не отправлять на сервер «лишние» знаки.
  return Math.round(value * 100) / 100;
}
