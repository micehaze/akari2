/* Личный кабинет */
function startsSoon(e){
  const t = new Date(e.date+'T'+e.from+':00').getTime();
  return (t - Date.now()) / 3600000 <= 24 && t > Date.now();
}
function renderCabinet(){
  renderCalendar();
  renderOrganizer();
  $('#cabStats').innerHTML = `<span class="badge">Посещено встреч: ${attended}</span><span class="badge">Проведено как организатор: ${orgConfirmed}</span>`;
  renderBookings();
  renderCheckin();
  const mine = EV.filter(e => going.has(e.id)).sort((a,b) => a.date.localeCompare(b.date));
  const e = mine.find(x => x.id === previewId) || mine[0];
  previewId = e ? e.id : null;
  if (!e) { $('#myCard').innerHTML = '<p class="empty" style="grid-column:1/-1">Пока нет записей.</p>'; }
  else {
    const reg = going.has(e.id);
    const canLink = reg && count(e) >= 3 && startsSoon(e);
    $('#myCard').innerHTML = `
      <div class="ph ph--${e.color}" style="position:relative">Фото${saved.has(e.id) ? '<span class="saved-tag">♥ В закладках</span>' : ''}</div>
      <div style="display:grid;gap:12px;align-content:start">
        <div class="row" style="justify-content:space-between">
          <span class="status status--open">Запись открыта</span>

        </div>
        <h3>${esc(e.title)}</h3>
        <dl class="kv">
          <dt>Дата</dt><dd>${dateText(e.date)}</dd>
          <dt>Продолжительность</dt><dd>${e.from}–${e.to}</dd>
          <dt>Участники</dt><dd>${count(e)}/${e.seats}</dd>
        </dl>
        <span class="status">${reg ? 'Вы записаны' : 'Вы не записаны'}</span>
        <button class="btn btn--amber btn--block" type="button" id="openBtn">Открыть</button>
        <button class="btn btn--block" type="button" id="linkBtn">Получить ссылку на локацию</button>
        <p class="lock" id="linkNote">${canLink ? 'Ссылка доступна: ' + esc(e.place) : (reg ? 'Ссылка откроется за 24 часа до начала, если наберется 3 участника.' : 'Ссылка доступна только записанным участникам.')}</p>
      </div>`;
    $('#linkBtn').addEventListener('click', () => openTicket(e.id));
  }
  $('#myEvents').innerHTML = EV.filter(e => e.org === 'Вы').map(e => `
    <div class="card" data-open="${e.id}" style="cursor:pointer">
      <div class="ph ph--${e.color}" style="aspect-ratio:4/3">Фото</div>
      <div class="ev__body"><div class="row" style="justify-content:space-between"><h3>${esc(e.title)}</h3>${e.done ? '<span class="status status--open">Пройдено</span>' : ''}</div><p class="meta">${dateText(e.date)}</p></div>
      ${e.done ? '' : `<div class="row" style="padding:0 14px 14px"><button class="btn" type="button" data-edit="${e.id}" style="margin:0">Редактировать</button><button class="btn" type="button" data-delete="${e.id}" style="margin:0">Удалить</button></div>`}
    </div>`).join('');
}
function renderCalendar(){
  const months = ['январь','февраль','март','апрель','май','июнь','июль','август','сентябрь','октябрь','ноябрь','декабрь'];
  $('#calTitle').textContent = `${months[calM]} ${calY}`;
  const first = new Date(calY, calM, 1);
  const offset = (first.getDay() + 6) % 7;
  const days = new Date(calY, calM+1, 0).getDate();
  const dows = ['Пн','Вт','Ср','Чт','Пт','Сб','Вс'].map(d => `<div class="cal__dow" role="columnheader">${d}</div>`).join('');
  let cells = '';
  for (let i = 0; i < 42; i++) {
    const d = new Date(calY, calM, 1 - offset + i);
    const key = ymd(d);
    const out = d.getMonth() !== calM;
    const evs = EV.filter(e => e.date === key && going.has(e.id));
    const chips = evs.map((e,j) => `<span class="cal__ev ${j%2?'cal__ev--b':''}">${esc(e.title)}</span>`).join('');
    cells += `<div class="cal__day ${out?'is-out':''} ${calSel===key?'is-sel':''}" data-date="${key}" ${out?'data-out="1"':''}><span class="cal__num">${d.getDate()}</span>${chips}</div>`;
  }
  $('#cal').innerHTML = dows + cells;
}
$('#calPrev').addEventListener('click', () => { calM--; if (calM < 0) { calM = 11; calY--; } calSel = null; renderCalendar(); });
$('#calNext').addEventListener('click', () => { calM++; if (calM > 11) { calM = 0; calY++; } calSel = null; renderCalendar(); });
$('#cal').addEventListener('click', ev => {
  // Клик по событию в календаре открывает его карточку, а не форму записи
  const o = ev.target.closest('[data-open]');
  if (o) { ev.preventDefault(); ev.stopPropagation(); openEvent(Number(o.dataset.open)); return; }
  const b = ev.target.closest('[data-date]'); if (!b || b.dataset.out) return;
  calSel = b.dataset.date;
  // Вся ячейка с событием сразу показывает его превью
  const dayEv = EV.find(e => e.date === calSel && going.has(e.id));
  if (dayEv) previewId = dayEv.id;
  renderCabinet();
});

