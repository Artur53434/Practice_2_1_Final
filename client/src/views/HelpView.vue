<script setup lang="ts">
import { RouterLink } from 'vue-router';
</script>

<template>
  <section class="card help">
    <h2>Как пользоваться приложением</h2>
    <p class="muted">
      Приложение ведёт учёт личных расходов: категории задают бюджет, статьи уточняют вид траты,
      транзакции фиксируют факт расхода. Ниже — порядок работы и правила, которые проверяет сервер.
    </p>

    <h3>С чего начать</h3>
    <ol class="help__list">
      <li>
        <strong>Создайте категорию</strong> на экране
        <RouterLink to="/categories">Категории</RouterLink>: название и месячный бюджет.
        Бюджет показывается в отчёте месяца и может быть равен нулю, если ограничение не нужно.
      </li>
      <li>
        <strong>Создайте статью расхода</strong> на экране
        <RouterLink to="/expense-items">Статьи расходов</RouterLink> и выберите её категорию.
        Статья должна быть <em>активной</em> — только активные статьи доступны при вводе транзакции.
      </li>
      <li>
        <strong>Внесите транзакцию</strong> кнопкой «Добавить транзакцию»: дата, сумма, комментарий
        и статья расхода. Несколько транзакций по одной статье в один день — это нормально.
      </li>
    </ol>

    <h3>Экраны</h3>
    <ul class="help__list">
      <li><strong>Обзор</strong> — сумма расходов за сегодня и стикер дня, быстрые ссылки на ввод трат.</li>
      <li>
        <strong>Транзакции</strong> — список с фильтрами «Всё время», «День» (выбор из календаря) и
        «Месяц», с постраничным выводом. В режиме «День» над таблицей показывается стикер дня.
      </li>
      <li>
        <strong>Бюджет месяца</strong> — сопоставление факта с бюджетами категорий: сколько
        израсходовано, сколько осталось, есть ли перерасход.
      </li>
      <li><strong>Категории</strong> — справочник: добавление, изменение, удаление, признак активности.</li>
      <li><strong>Статьи расходов</strong> — справочник статей с фильтром по категории.</li>
    </ul>

    <h3>Правила учёта</h3>
    <ul class="help__list">
      <li>
        Суммарные траты за один день не могут превышать <strong>1 000 000 ₽</strong>. При превышении
        сервер отклонит операцию и покажет причину — введённые данные останутся в форме.
      </li>
      <li>
        В новой транзакции можно выбрать только <strong>активную</strong> статью. Если статьи нет
        в списке — проверьте её признак активности на экране «Статьи расходов».
      </li>
      <li>
        Если статья была деактивирована уже после создания транзакции, поле «Статья расхода»
        у этой транзакции <strong>заблокировано</strong>; дату, сумму и комментарий менять можно.
      </li>
      <li>
        Категорию со статьями и статью с транзакциями удалить нельзя — сначала удалите или перенесите
        вложенные записи.
      </li>
      <li>
        Признак активности категории влияет только на бюджетирование и отчёты, но не на выбор статьи.
      </li>
    </ul>

    <h3>Стикер дня</h3>
    <p class="muted">Цвет стикера определяется суммой трат за выбранный день:</p>
    <ul class="help__list">
      <li><span class="help__marker help__marker--green" aria-hidden="true" />менее 500 ₽ — зелёный: день прошёл экономно;</li>
      <li><span class="help__marker help__marker--yellow" aria-hidden="true" />от 500 до 2000 ₽ включительно — жёлтый: траты в пределах обычного;</li>
      <li><span class="help__marker help__marker--red" aria-hidden="true" />более 2000 ₽ — красный: день был затратным.</li>
    </ul>

    <h3>Частые сообщения об ошибках</h3>
    <ul class="help__list">
      <li><strong>400</strong> — данные не прошли проверку: сообщения выводятся под соответствующими полями.</li>
      <li><strong>404</strong> — запись не найдена: возможно, её уже удалили в другой вкладке.</li>
      <li>
        <strong>409</strong> — нарушено правило: дубль названия, удаление категории со статьями или
        статьи с транзакциями, превышение дневного лимита, неактивная статья.
      </li>
      <li>
        <strong>Сеть недоступна</strong> — не запущен сервер API. Запустите его командой
        <code>dotnet run --project src\Finance.Api</code> в корне решения и повторите попытку.
      </li>
    </ul>

    <div class="help__actions">
      <RouterLink class="btn btn--primary" to="/transactions/new">Добавить транзакцию</RouterLink>
      <RouterLink class="btn" to="/">На обзор</RouterLink>
    </div>
  </section>
</template>

<style scoped>
.help {
  max-width: 760px;
}

.help h3 {
  margin-top: var(--space-5);
  margin-bottom: var(--space-2);
}

.help__list {
  margin: 0 0 var(--space-3);
  padding-left: var(--space-5);
}

.help__list li {
  margin-bottom: var(--space-2);
}

.help__marker {
  display: inline-block;
  width: 10px;
  height: 10px;
  margin-right: var(--space-2);
  border-radius: 50%;
}

.help__marker--green {
  background: var(--color-sticker-green-fg);
}

.help__marker--yellow {
  background: var(--color-sticker-yellow-fg);
}

.help__marker--red {
  background: var(--color-sticker-red-fg);
}

.help__actions {
  display: flex;
  flex-wrap: wrap;
  gap: var(--space-2);
  margin-top: var(--space-5);
}

code {
  padding: 1px var(--space-1);
  border-radius: var(--radius-sm);
  background: var(--color-bg);
  font-family: Consolas, 'Courier New', monospace;
  font-size: 0.9em;
}
</style>
