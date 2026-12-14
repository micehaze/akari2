/* Календарь: сетка месяца строится из /Calendar/Events. Текст вставляется только через textContent. */
(function () {
  const root = document.getElementById('calendar');
  if (!root) return;
  const grid = root.querySelector('.cal__grid'), title = root.querySelector('.cal__month'),
        agenda = root.querySelector('.cal__agenda'), state = root.querySelector('.cal__state');
  const today = new Date();
  let year = today.getFullYear(), month = today.getMonth(), category = '', token = 0;
  const pad = n => String(n).padStart(2, '0');
  const el = (tag, cls, text) => { const n = document.createElement(tag); if (cls) n.className = cls; if (text != null) n.textContent = text; return n; };
  const stateMsg = (text) => { state.hidden = !text; state.textContent = ''; if (text) state.append(el('span', 'dim', text)); };

  let selected = 0;
  const picker = root.querySelector('.cal__pick');
  function pickDay(day) {
    selected = day;
    grid.querySelectorAll('.cal__day').forEach(c => c.classList.toggle('is-sel', !!day && c.querySelector('.cal__num')?.textContent === String(day)));
    agenda.querySelectorAll('.cardbox').forEach(t => { t.hidden = !!day && t.dataset.day !== String(day); });
    if (picker) {
      picker.classList.toggle('is-on', !!day);
      picker.querySelector('[data-pick-label]').textContent = day ? `Показаны встречи ${day} числа` : '';
    }
  }
  if (picker) picker.querySelector('[data-pick-all]').addEventListener('click', () => pickDay(0));

  function render(events) {
    selected = 0;
    if (picker) picker.classList.remove('is-on');
    title.textContent = new Date(year, month, 1).toLocaleDateString('ru-RU', { month: 'long', year: 'numeric' });
    grid.querySelectorAll('.cal__day').forEach(n => n.remove());
    agenda.textContent = '';
    const lead = (new Date(year, month, 1).getDay() + 6) % 7, days = new Date(year, month + 1, 0).getDate();
    for (let i = 0; i < lead; i++) grid.append(el('div', 'cal__day is-out'));
    for (let d = 1; d <= days; d++) {
      const cell = el('div', 'cal__day');
      if (year === today.getFullYear() && month === today.getMonth() && d === today.getDate()) cell.classList.add('is-today');
      cell.append(el('span', 'cal__num', d));
      const list = events.filter(e => e.day === d), dots = el('div', 'cal__dots');
      list.forEach(e => {
        const a = el('a', 'cal__ev', `${e.time} ${e.title}`);
        a.href = e.url; a.title = `${e.title}, ${e.location}`; a.style.setProperty('--cat', e.color);
        cell.append(a);
        const dot = el('i'); dot.style.setProperty('--cat', e.color); dots.append(dot);
      });
      cell.append(dots);
      /* На телефоне касание дня оставляет в списке только его встречи */
      if (list.length) {
        cell.tabIndex = 0;
        cell.setAttribute('role', 'button');
        cell.setAttribute('aria-label', `${d}: встреч ${list.length}`);
        const pick = () => { if (matchMedia('(max-width: 860px)').matches) pickDay(selected === d ? 0 : d); };
        cell.addEventListener('click', pick);
        cell.addEventListener('keydown', ev => { if (ev.key === 'Enter' || ev.key === ' ') { ev.preventDefault(); pick(); } });
      }
      grid.append(cell);
    }
    /* На телефоне события читаются списком под сеткой */
    events.forEach(e => {
      const box = el('div', 'cardbox cardbox--ticket'); box.dataset.day = e.day;
      const a = el('a', 'ticket'); a.href = e.url; a.style.setProperty('--cat', e.color);
      const stub = el('span', 'ticket__stub');
      stub.append(el('span', 'ticket__day', pad(e.day)), el('span', 'ticket__mon', e.time));
      const main = el('span', 'ticket__main');
      main.append(el('h3', '', e.title), el('span', 'faint', e.location));
      a.append(stub, main);
      box.append(a, actions(e)); agenda.append(box);
    });
    stateMsg(events.length ? '' : 'В этом месяце пока тихо. Попробуйте другой фильтр или месяц.');
  }

  /* Те же кнопки «+» и «♥», что в Афише и Фандоме. Нажатия обрабатывает site.js (.js-act). */
  function actButton(e, act, on) {
    const plus = act === 'join';
    const b = el('button', `cact ${plus ? 'cact--plus' : 'cact--heart'}${on ? ' is-on' : ''}`, plus ? (on ? '✓' : '+') : '♥');
    b.title = plus ? (on ? 'Вы записаны. Нажмите, чтобы отменить' : 'Записаться') : (on ? 'Убрать из избранного' : 'В избранное');
    b.setAttribute('aria-label', `${b.title}: ${e.title}`);
    if (!e.signedIn) { b.type = 'button'; b.dataset.openModal = 'auth-modal'; return b; }
    b.type = 'submit'; b.setAttribute('aria-pressed', on ? 'true' : 'false');
    const f = el('form', 'js-act'); f.method = 'post'; f.dataset.act = act;
    if (plus) { f.action = on ? e.leaveUrl : e.joinUrl; f.dataset.join = e.joinUrl; f.dataset.leave = e.leaveUrl; }
    else f.action = e.favUrl;
    f.append(b); return f;
  }
  function actions(e) {
    const box = el('div', 'cardacts'); box.dataset.meeting = e.id;
    if (!e.past) box.append(actButton(e, 'join', e.registered));
    box.append(actButton(e, 'fav', e.favorite));
    return box;
  }

  async function load() {
    const mine = ++token;
    state.hidden = false; state.textContent = '';
    const hearts = el('span', 'hearts hearts--load');
    for (let i = 0; i < 8; i++) { const h = el('i', '', '♥'); h.style.setProperty('--i', i); hearts.append(h); }
    state.append(hearts);
    try {
      const url = (root.dataset.endpoint || '/Calendar/Events') + `?year=${year}&month=${month + 1}&category=${encodeURIComponent(category)}`;
      const res = await fetch(url, { headers: { 'X-Requested-With': 'XMLHttpRequest' } });
      if (!res.ok) throw new Error(res.status);
      const data = await res.json();
      if (mine === token) render(data);
    } catch {
      if (mine === token) { render([]); stateMsg('Не удалось загрузить календарь. Обновите страницу.'); }
    }
  }
  const go = delta => { const d = new Date(year, month + delta, 1); year = d.getFullYear(); month = d.getMonth(); load(); };
  root.querySelector('[data-prev]').addEventListener('click', () => go(-1));
  root.querySelector('[data-next]').addEventListener('click', () => go(1));
  root.querySelector('[data-today]').addEventListener('click', () => { year = today.getFullYear(); month = today.getMonth(); load(); });
  root.querySelectorAll('[data-cat]').forEach(b => b.addEventListener('click', () => {
    category = b.dataset.cat;
    root.querySelectorAll('[data-cat]').forEach(x => { x.classList.toggle('is-on', x === b); x.setAttribute('aria-pressed', x === b); });
    load();
  }));
  load();
})();
