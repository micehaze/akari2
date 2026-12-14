/* Личный кабинет: календарь с моими мероприятиями слева и карточка выбранного справа.
   Данные приходят в <script type="application/json">, на страницу текст попадает только через textContent. */
(function () {
  const root = document.getElementById('cabinet'), dataEl = document.getElementById('cab-data');
  if (!root || !dataEl) return;
  let events = [];
  try { events = JSON.parse(dataEl.textContent) || []; } catch { events = []; }

  const grid = root.querySelector('.cal__grid'), title = root.querySelector('.cal__month'), dayList = root.querySelector('[data-day-list]');
  const card = root.querySelector('[data-cv-card]'), empty = root.querySelector('[data-cv-empty]');
  const cv = name => card.querySelector(`[data-cv="${name}"]`);
  const el = (tag, cls, text) => { const n = document.createElement(tag); if (cls) n.className = cls; if (text != null) n.textContent = text; return n; };
  const today = new Date();
  let tag = '', selectedId = 0;

  /* Стартовый месяц: ближайшая будущая встреча, иначе текущий месяц */
  const next = events.find(e => !e.past);
  let year = next ? next.year : today.getFullYear(), month = next ? next.month - 1 : today.getMonth();

  const visible = () => events.filter(e => !tag || (e.tags || []).includes(tag));

  function show(e) {
    selectedId = e ? e.id : 0;
    card.hidden = !e; empty.hidden = !!e;
    root.querySelectorAll('.cal__day').forEach(c => c.classList.toggle('is-sel', Boolean(e && c.dataset.ids && c.dataset.ids.split(',').includes(String(e.id)))));
    if (!e) return;
    card.style.setProperty('--cat', e.color);
    const img = cv('poster'); img.src = e.poster; img.alt = '';
    const badges = cv('badges'); badges.textContent = '';
    if (e.registered) badges.append(el('span', 'tag', e.past ? 'Был(а) на встрече' : 'Я записан(а)'));
    if (e.favorite) badges.append(el('span', 'tag tag--heart', '♥ Избранное'));
    if (e.past) badges.append(el('span', 'tag tag--past', 'Прошло'));
    const t = cv('title'); t.textContent = e.title; t.href = e.url;
    cv('date').textContent = e.date; cv('time').textContent = e.time; cv('place').textContent = e.location;
    cv('desc').textContent = e.description;
    const tags = cv('tags'); tags.textContent = '';
    (e.tags || []).forEach(n => tags.append(el('span', 'chip chip--mini', '#' + n)));
    cv('link').href = e.url;
    const ticket = cv('ticket'), ics = cv('ics');
    ticket.hidden = !e.ticketUrl; if (e.ticketUrl) ticket.href = e.ticketUrl;
    ics.hidden = e.past; ics.href = e.icsUrl;
    cv('map').href = e.mapUrl;
  }

  function listDay(list) {
    dayList.textContent = '';
    dayList.hidden = list.length < 2;
    list.forEach(e => {
      const b = el('button', 'chip' + (e.id === selectedId ? ' is-on' : ''), `${e.time} ${e.title}`);
      b.type = 'button'; b.style.setProperty('--cat', e.color);
      b.addEventListener('click', () => { show(e); listDay(list); });
      dayList.append(b);
    });
  }

  function render() {
    title.textContent = new Date(year, month, 1).toLocaleDateString('ru-RU', { month: 'long', year: 'numeric' });
    grid.querySelectorAll('.cal__day').forEach(n => n.remove());
    dayList.hidden = true;
    const lead = (new Date(year, month, 1).getDay() + 6) % 7, days = new Date(year, month + 1, 0).getDate();
    const mine = visible().filter(e => e.year === year && e.month === month + 1);
    for (let i = 0; i < lead; i++) grid.append(el('div', 'cal__day is-out'));
    for (let d = 1; d <= days; d++) {
      const cell = el('div', 'cal__day');
      if (year === today.getFullYear() && month === today.getMonth() && d === today.getDate()) cell.classList.add('is-today');
      cell.append(el('span', 'cal__num', d));
      const list = mine.filter(e => e.day === d);
      if (list.length) {
        const marks = el('div', 'cal__marks');
        list.forEach(e => {
          const m = el('i', 'mk ' + (e.past ? 'mk--past' : e.registered ? 'mk--reg' : 'mk--fav'));
          m.style.setProperty('--cat', e.color);
          marks.append(m);
        });
        cell.append(marks);
        cell.append(el('span', 'cal__peek', list[0].title));
        cell.dataset.ids = list.map(e => e.id).join(',');
        cell.classList.add('has-ev');
        cell.tabIndex = 0;
        cell.setAttribute('role', 'button');
        cell.setAttribute('aria-label', `${d}: ${list.map(e => e.title).join(', ')}`);
        const pick = () => { show(list[0]); listDay(list); };
        cell.addEventListener('click', pick);
        cell.addEventListener('keydown', ev => { if (ev.key === 'Enter' || ev.key === ' ') { ev.preventDefault(); pick(); } });
      }
      grid.append(cell);
    }
    const current = mine.find(e => e.id === selectedId) || mine.find(e => !e.past) || mine[0];
    show(current || null);
  }

  root.querySelector('[data-prev]').addEventListener('click', () => { const d = new Date(year, month - 1, 1); year = d.getFullYear(); month = d.getMonth(); render(); });
  root.querySelector('[data-next]').addEventListener('click', () => { const d = new Date(year, month + 1, 1); year = d.getFullYear(); month = d.getMonth(); render(); });
  root.querySelectorAll('[data-cab-tag]').forEach(b => b.addEventListener('click', () => {
    tag = b.dataset.cabTag;
    root.querySelectorAll('[data-cab-tag]').forEach(x => { x.classList.toggle('is-on', x === b); x.setAttribute('aria-pressed', x === b); });
    /* Переходим к месяцу первой подходящей встречи, чтобы фильтр сразу что-то показал */
    const first = visible().find(e => !e.past) || visible()[0];
    if (first) { year = first.year; month = first.month - 1; }
    render();
  }));
  render();
})();
