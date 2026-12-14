/* Назад, доступность и 24-часовое окно записи */
$('#backBtn').addEventListener('click', () => { location.hash = previousPage || 'communities'; });
const regClosed = e => startMs(e) - Date.now() <= 24 * 3600000;
const isFull = e => free(e) <= 0;
const availOpen = e => !isFull(e) && !regClosed(e);
const availBadge = e => availOpen(e)
  ? '<span class="status status--open">Свободно</span>'
  : '<span class="status status--closed">Занято · запись закрыта</span>';

$('#demoCheckinBtn').addEventListener('click', () => {
  demoCheckin = !demoCheckin;
  $('#demoCheckinBtn').classList.toggle('is-on', demoCheckin);
  renderCabinet();
  toast(demoCheckin ? 'Демо: чек-ин открыт' : 'Демо: чек-ин закрыт');
});

$('#demoStatus').addEventListener('click', ev => {
  const b = ev.target.closest('[data-attend]'); if (!b) return;
  attended = Number(b.dataset.attend);
  renderCabinet(); renderCreate();
  toast(canCreate() ? 'Доступ к созданию открыт' : 'Доступ к созданию закрыт');
});

