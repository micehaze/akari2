/* Карточка мероприятия */
function renderEvent(){
  const e = EV.find(x => x.id === currentId) || EV[0];
  const isIn = isAuthed && going.has(e.id);
  const isOwner = isAuthed && e.org === 'Вы';
  $('#evTags').innerHTML = `<span class="pill pill--static">${esc(REG[e.region])}</span>` + e.tags.map(t => `<span class="tag">#${esc(t)}</span>`).join(' ');
  $('#evPoster').className = `ph ph--${e.color} event__poster`;
  document.querySelectorAll('[data-r]').forEach(p => p.classList.toggle('is-on', p.dataset.r === e.region));
  $('#evDesc').textContent = e.desc || DESC[e.id] || '';
  $('#evTitle').textContent = e.title;
  renderPlace(e);
  $('#evPrice').textContent = priceText(e.price);
  $('#evDate').textContent = dateText(e.date);
  $('#evTime').textContent = `${e.from}–${e.to}`;
  $('#evOrg').textContent = e.org;
  $('#evFree').textContent = availOpen(e) ? 'Свободно · ' + seatsText(e) : 'Занято · запись закрыта';
  $('#evSeats').textContent = `${count(e)}/${e.seats} участников`;
  const btn = $('#evBtn');
  btn.hidden = isOwner;
  if (isOwner) { $('#evNote').innerHTML = '<span class="badge">Вы организатор этого мероприятия</span>'; }
  else if (isIn) { btn.textContent = 'Отменить запись'; btn.disabled = !canCancel(e); $('#evNote').textContent = canCancel(e) ? 'Вы записаны. Отписаться можно до 24 часов до начала.' : 'Отписаться от мероприятия нельзя менее чем за 24 часа до начала'; }
  else if (availOpen(e)) { btn.textContent = isAuthed ? 'Записаться' : 'Войдите, чтобы записаться'; btn.disabled = false; $('#evNote').textContent = 'Запись открыта. Встреча состоится, если наберется 3 участника.'; }
  else { btn.textContent = isFull(e) ? 'Мест нет' : 'Запись закрыта'; btn.disabled = true; $('#evNote').textContent = isFull(e) ? 'Все места заняты.' : 'Запись закрыта: до начала меньше 24 часов.'; }
  const bm = $('#evBookmark');
  const on = isAuthed && saved.has(e.id);
  bm.dataset.save = e.id;
  bm.classList.toggle('is-on', on);
  bm.textContent = on ? '♥' : '♡';
  bm.setAttribute('aria-pressed', String(on));
  bm.setAttribute('aria-label', on ? 'Убрать из сохраненных' : 'Сохранить');
  $('#evSimilar').innerHTML = EV.filter(x => x.id !== e.id).sort((a,b) => (b.region===e.region) - (a.region===e.region)).slice(0,3).map(card).join('');
}
$('#evBtn').addEventListener('click', () => {
  if (!requireAuth('Войдите или зарегистрируйтесь, чтобы записаться на мероприятие')) return;
  const e = EV.find(x => x.id === currentId);
  if (going.has(e.id)) cancelSignUp(e.id); else signUp(e.id);
  renderEvent();
});



