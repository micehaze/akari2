/* Чек-ин: код организатора и отметки присутствия */
/* Окно чек-ина: 24 часа с начала мероприятия */
let demoCheckin = false; // демо: принудительно открыть чек-ин

const startMs = e => new Date(e.date + 'T' + e.from + ':00').getTime();
const checkinOpen = e => demoCheckin || (Date.now() >= startMs(e) && Date.now() <= startMs(e) + 24 * 3600000);
function checkinNote(e){
  const now = Date.now(), s = startMs(e);
  if (demoCheckin) return 'Демо: чек-ин открыт. Код активен в течение 24 часов с начала мероприятия';
  if (now < s) return 'Код активен в течение 24 часов с начала мероприятия. Чек-ин откроется со стартом встречи';
  if (now <= s + 24 * 3600000) return 'Код активен в течение 24 часов с начала мероприятия. Чек-ин открыт';
  return 'Чек-ин закрыт: 24 часа с начала мероприятия истекли';
}
const isOwnKey = key => { const e = EV.find(x => x.id === Number(key.split('|')[0])); return !!e && e.org === 'Вы'; };
const MOCK_NAMES = ['Аня', 'Миша', 'Лена', 'Игорь', 'Соня', 'Даша'];
const codeOf = e => e.code || String(1000 + (e.id * 3719) % 9000);
function participantsOf(e){
  const list = [];
  for (let i = 0; i < e.taken; i++) list.push({key: e.id + '|m' + i, name: MOCK_NAMES[(e.id + i) % MOCK_NAMES.length]});
  if (going.has(e.id) || e.org === 'Вы') list.push({key: e.id + '|me', name: 'Вы'});
  return list;
}
function togglePresent(key){
  const isMe = key.endsWith('|me') && !isOwnKey(key); // организатор не повышает свой счётчик посещений
  if (attendSet.has(key)) { attendSet.delete(key); if (isMe) attended = Math.max(0, attended - 1); }
  else { attendSet.add(key); if (isMe) attended += 1; }
  renderCabinet();
}
function checkIn(id, code){
  const e = EV.find(x => x.id === id);
  if (!isAuthed || !e || !going.has(id)) { toast('Код могут ввести только зарегистрированные участники'); return; }
  if (!checkinOpen(e)) { toast('Чек-ин закрыт. Включите «Демо: чек-ин открыт» в личном кабинете'); return; }
  const key = id + '|me';
  if (attendSet.has(key)) { toast('Посещение уже подтверждено'); return; }
  const typed = String(code).trim();
  if (typed !== '1234' && typed !== codeOf(e)) { toast('Неверный код. Уточните его у организатора'); return; }
  attendSet.add(key); if (e.org !== 'Вы') attended += 1;
  toast('Посещение подтверждено');
  renderCabinet();
}
function renderCheckin(){
  const mine = EV.filter(e => e.org === 'Вы' && !e.done);
  $('#checkinList').innerHTML = mine.length ? mine.map(e => {
    const ppl = participantsOf(e).sort((a, b) => b.key.endsWith('|me') - a.key.endsWith('|me'));
    const rows = ppl.length ? ppl.map(p => {
      const here = attendSet.has(p.key);
      return `<div class="agenda__item"><span>${esc(p.name)}${p.key.endsWith('|me') && e.org === 'Вы' ? ' <span class="tag">Организатор</span>' : ''} · <b>${here ? 'Пришёл' : 'Ожидается'}</b></span><button class="btn" type="button" data-present="${p.key}" style="min-height:34px;padding:0 12px">${here ? 'Снять отметку' : 'Отметить присутствие'}</button></div>`;
    }).join('') : '<p class="muted" style="font-size:14px">Пока никто не записался</p>';
    return `<div class="panel"><div class="row" style="justify-content:space-between"><h3>${esc(e.title)}</h3><span class="badge">Код: ${codeOf(e)}</span></div><p class="muted" style="font-size:13px">${checkinNote(e)}</p>${rows}<div class="row" style="justify-content:flex-end"><button class="btn btn--amber" type="button" data-confirm="${e.id}">Подтвердить</button></div></div>`;
  }).join('') : '<p class="empty">Создайте мероприятие, чтобы здесь появился код подтверждения.</p>';
}
function renderBookings(){
  const list = EV.filter(e => going.has(e.id));
  $('#myBookings').innerHTML = list.length ? list.map(e => {
    const done = attendSet.has(e.id + '|me');
    return `<div class="panel"><div class="row" style="justify-content:space-between"><h3>${esc(e.title)}</h3><span class="status ${done ? '' : 'status--open'}">${done ? 'Посещено' : 'Ожидается'}</span></div><p class="muted" style="font-size:14px">${dateText(e.date)}, ${e.from}–${e.to}</p>${done ? '' : `<p class="muted" style="font-size:13px">${checkinNote(e)}</p><p class="tags-hint">Демо-код: 1234</p><div class="row"><input id="ci-${e.id}" inputmode="numeric" maxlength="4" placeholder="Демо-код: 1234" style="max-width:180px"><button class="btn btn--amber" type="button" data-checkin="${e.id}">Подтвердить посещение</button><button class="btn" type="button" data-demo="${e.id}">Ввести демо-код 1234</button></div>`}</div>`;
  }).join('') : '<p class="empty">Вы пока никуда не записаны.</p>';
}
$('#checkinList').addEventListener('click', ev => {
  const b = ev.target.closest('[data-present]'); if (b) togglePresent(b.dataset.present);
  const c = ev.target.closest('[data-confirm]'); if (c) confirmEvent(Number(c.dataset.confirm));
});
$('#myBookings').addEventListener('click', ev => {
  const d = ev.target.closest('[data-demo]'); if (d) { checkIn(Number(d.dataset.demo), '1234'); return; }
  const b = ev.target.closest('[data-checkin]'); if (!b) return;
  const id = Number(b.dataset.checkin);
  checkIn(id, $('#ci-' + id).value);
});

