/* Организатор: доступ к созданию мероприятий и демо-переключатель */
function renderOrganizer(){
  const st = $('#attendStatus'); if (!st) return;
  st.textContent = `Посещено мероприятий: ${attended}. Нужно для создания: ${ORGANIZER_MIN}. Подтверждено как организатор: ${orgConfirmed}.`;
  $$('[data-attend]').forEach(b => b.classList.toggle('is-on', Number(b.dataset.attend) === attended));
  $('#organizerNote').textContent = canCreate() ? 'Вы проверенный организатор: можно создавать мероприятия.' : `Создавать мероприятия пока нельзя: нужно посетить ${ORGANIZER_MIN} мероприятия.`;
}
function renderCreate(){
  const can = canCreate();
  $('#createBody').hidden = !can;
  const lock = $('#createLock');
  lock.hidden = can;
  lock.textContent = can ? '' : (!isAuthed
    ? 'Сначала войдите в аккаунт. Создавать свои мероприятия могут только проверенные участники.'
    : `Создавать свои мероприятия могут только проверенные участники. Посетите хотя бы ${ORGANIZER_MIN} мероприятия, чтобы открыть доступ.`);
  renderOrganizer();
}
/* Переход из превью в ленту мероприятий и рекомендаций */
function openFeed(id){
  if (!id) return;
  feedFocus = id;
  if (location.hash === '#communities') route(); else location.hash = 'communities';
}
$('#myCard').style.cursor = 'pointer';
$('#myCard').addEventListener('click', ev => {
  const btn = ev.target.closest('button'); if (btn && btn.id !== 'openBtn') return; // «Получить ссылку» и другие кнопки работают сами
  openEvent(previewId);
});
/* Форма создания и редактирования мероприятия */
function openCreate(id){
  const src = EV.find(x => x.id === id);
  if (src && src.done) { toast('Подтверждённое мероприятие нельзя редактировать'); return; }
  editId = id || null;
  if (location.hash === '#create') route(); else location.hash = 'create';
}
function fillForm(e){
  $('#createHead').textContent = e ? 'Редактирование мероприятия' : 'Создание карточки мероприятия';
  $('#createSubmit').textContent = e ? 'Сохранить изменения' : 'Создать мероприятие';
  $('#cTitle').value = e ? e.title : '';
  venuePick = e && e.partner ? PARTNER[e.partner] : null;
  platformPick = e && e.platform ? e.platform : null;
  $('#cType').value = e ? ltypeOf(e) : 'cafe';
  $('#cPlace').value = e && ltypeOf(e) !== 'online' ? e.place : '';
  $('#cMap').value = e && e.mapUrl ? e.mapUrl : '';
  renderVenue();
  if ($('#cLink')) $('#cLink').value = e && e.link ? e.link : '';
  $('#cEntry').value = e && e.price ? 'paid' : 'free';
  $('#cBudget').value = e ? e.price : 0;
  $('#cBudgetOut').textContent = Number($('#cBudget').value).toLocaleString('ru-RU') + ' ₽';
  $('#cDate').value = e ? e.date : '';
  $('#cFrom').value = e ? e.from : '';
  $('#cTo').value = e ? e.to : '';
  $$('input[name=seats]').forEach(r => r.checked = Number(r.value) === (e ? e.seats : 3));
  $('#cRegion').value = e ? e.region : 'japan';
  $('#cTags').value = e && e.tags[0] ? e.tags[0] : 'к-поп';
  ['cTitleErr','cPlaceErr','cDateErr','cTimeErr'].forEach(i => $('#'+i).textContent = '');
}
$('#newEventBtn').addEventListener('click', () => openCreate(null));
$('#myEvents').addEventListener('click', ev => {
  const b = ev.target.closest('[data-edit]'); if (b) openCreate(Number(b.dataset.edit));
  const d = ev.target.closest('[data-delete]'); if (d) confirmDelete(Number(d.dataset.delete));
});
