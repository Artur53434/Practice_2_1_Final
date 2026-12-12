import { computed, ref, type ComputedRef, type Ref } from 'vue';

/**
 * Тема оформления.
 * - 'system' — следовать настройке операционной системы (по умолчанию);
 * - 'light' / 'dark' — явный выбор пользователя, он приоритетнее системного.
 */
export type ThemeMode = 'light' | 'dark' | 'system';

/** Тема, которая реально применена к документу. */
export type ResolvedTheme = 'light' | 'dark';

/** Контроллер темы, который возвращает useTheme. */
export interface ThemeController {
  /** Выбранный режим: light | dark | system. */
  mode: Ref<ThemeMode>;
  /** Фактическая тема с учётом системной настройки. */
  resolved: ComputedRef<ResolvedTheme>;
  /** Устанавливает режим, сохраняет выбор и применяет тему к документу. */
  setMode: (next: ThemeMode) => void;
  /** Переключает между светлой и тёмной темой от текущей фактической. */
  toggle: () => void;
}

/** Ключ, под которым выбор пользователя сохраняется в localStorage. */
const STORAGE_KEY = 'finance-theme';

/** Медиазапрос системной темы. */
const DARK_QUERY = '(prefers-color-scheme: dark)';

/** Проверяет, что значение является допустимым режимом темы. */
function isThemeMode(value: unknown): value is ThemeMode {
  return value === 'light' || value === 'dark' || value === 'system';
}

/** Возвращает медиазапрос системной темы либо null, если среда его не поддерживает (SSR, тесты). */
function getDarkMediaQuery(): MediaQueryList | null {
  if (typeof window === 'undefined' || typeof window.matchMedia !== 'function') {
    return null;
  }

  return window.matchMedia(DARK_QUERY);
}

/** Читает сохранённый режим; по умолчанию — 'system'. */
export function readStoredMode(): ThemeMode {
  try {
    const stored = window.localStorage.getItem(STORAGE_KEY);

    return isThemeMode(stored) ? stored : 'system';
  } catch {
    // Приватный режим браузера может запрещать доступ к localStorage.
    return 'system';
  }
}

/** Реактивная системная настройка: нужна, чтобы computed пересчитывался при смене темы ОС. */
const systemPrefersDark = ref<boolean>(getDarkMediaQuery()?.matches ?? false);

/** Выбранный режим общий для всего приложения: кнопка и будущие потребители синхронны. */
const mode = ref<ThemeMode>(readStoredMode());

/** Фактическая тема: явный выбор либо системная настройка. */
const resolved = computed<ResolvedTheme>(() => {
  if (mode.value === 'system') {
    return systemPrefersDark.value ? 'dark' : 'light';
  }

  return mode.value;
});

/** Применяет текущую фактическую тему к документу через атрибут data-theme. */
function apply(): void {
  if (typeof document === 'undefined') {
    return;
  }

  document.documentElement.dataset['theme'] = resolved.value;
}

/** Устанавливает режим, сохраняет его и применяет тему. */
function setMode(next: ThemeMode): void {
  mode.value = next;

  try {
    window.localStorage.setItem(STORAGE_KEY, next);
  } catch {
    // Сохранение недоступно — тема продолжит работать до перезагрузки страницы.
  }

  apply();
}

/** Переключает тему от текущей фактической: из system+dark первый клик даёт светлую. */
function toggle(): void {
  setMode(resolved.value === 'dark' ? 'light' : 'dark');
}

/**
 * Применяет тему до монтирования приложения, чтобы не было вспышки светлой темы
 * при загрузке в тёмном оформлении. Вызывается из main.ts.
 */
export function applyTheme(initialMode: ThemeMode = mode.value): void {
  mode.value = initialMode;
  apply();
}

// Единственный подписчик на системную тему: перерисовываем документ,
// только пока пользователь не выбрал тему явно.
getDarkMediaQuery()?.addEventListener('change', (event) => {
  systemPrefersDark.value = event.matches;

  if (mode.value === 'system') {
    apply();
  }
});

/** Возвращает контроллер темы для компонентов. */
export function useTheme(): ThemeController {
  return { mode, resolved, setMode, toggle };
}
