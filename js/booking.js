/* Запись и отмена: сохранение и запись хранятся в разных наборах */
function canCancel(e){
  return new Date(e.date + 'T' + e.from + ':00').getTime() - Date.now() > 24 * 3600000;
}
function signUp(id){
  if (!requireAuth('Войдите или зарегистрируйтесь, чтобы записаться на мероприятие')) return;
  const e = EV.find(x => x.id === id);
  if (!e || going.has(id)) return;
  if (e.org === 'Вы') { toast('Вы организатор этого мероприятия'); return; }
  if (!availOpen(e)) { toast(free(e) <= 0 ? 'Мест нет' : 'Запись закрыта: до начала меньше 24 часов'); return; }
  going.add(id);
  toast('Вы записаны на встречу');
  refreshSaved(id);
}
function cancelSignUp(id){
  const e = EV.find(x => x.id === id);
  if (!e || !going.has(id)) return;
  if (!canCancel(e)) { toast('Отписаться от мероприятия нельзя менее чем за 24 часа до начала'); return; }
  going.delete(id);
  toast('Запись отменена');
  refreshSaved(id);
}
function savedCard(e){
  const reg = going.has(e.id);
  const owner = isAuthed && e.org === 'Вы';
  const cta = owner ? '<span class="badge">Вы организатор этого мероприятия</span>' : reg
    ? '<span class="status status--open">Вы записаны</span>'
    : `<button class="btn btn--amber btn--block" type="button" data-signup="${e.id}" ${!availOpen(e) ? 'disabled' : ''}>${!availOpen(e) ? (isFull(e) ? 'Мест нет' : 'Запись закрыта') : 'Записаться'}</button>`;
  return `<div class="saved-item">${card(e)}${cta}</div>`;
}
$('#savedGrid').addEventListener('click', ev => {
  const b = ev.target.closest('[data-signup]');
  if (b) signUp(Number(b.dataset.signup));
});
/* Удаление мероприятия организатором с подтверждением */
function confirmDelete(id){
  const e = EV.find(x => x.id === id);
  if (!e || !canCreate()) return;
  if (e.done) { toast('Подтверждённое мероприятие нельзя удалить'); return; }
  $('#modalBody').innerHTML = `<h2>Вы точно хотите удалить мероприятие?</h2><p>«${esc(e.title)}» пропадёт из «Моих мероприятий», календаря и общей ленты.</p><div class="row"><button class="btn btn--dark" type="button" id="confirmDel">Удалить</button><button class="btn" type="button" id="cancelDel">Отмена</button></div>`;
  $('#confirmDel').addEventListener('click', () => { deleteEvent(id); closeModal(); });
  $('#cancelDel').addEventListener('click', closeModal);
  $('#modal').hidden = false;
}
function deleteEvent(id){
  const i = EV.findIndex(x => x.id === id);
  if (i >= 0) EV.splice(i, 1);
  going.delete(id); saved.delete(id);
  toast('Мероприятие удалено');
  if (!$('[data-view="cabinet"]').hidden) renderCabinet();
  if (!$('[data-view="communities"]').hidden) renderCatalog();
  if (!$('[data-view="saved"]').hidden) renderSaved();
}

