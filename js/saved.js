/* Сохранение: закладка на фото не открывает карточку */
function toggleSave(id){
  if (!requireAuth()) return;
  if (saved.has(id)) { saved.delete(id); toast('Удалено из закладок'); }
  else { saved.add(id); toast('Добавлено в закладки'); }
  refreshSaved(id);
}
function refreshSaved(id){
  $$('[data-save="' + id + '"]').forEach(b => {
    const on = isAuthed && saved.has(id);
    b.classList.toggle('is-on', on);
    b.textContent = on ? '♥' : '♡';
    b.setAttribute('aria-pressed', String(on));
    b.setAttribute('aria-label', on ? 'Убрать из сохраненных' : 'Сохранить');
  });
  if (!$('[data-view="saved"]').hidden) renderSaved();
  if (!$('[data-view="cabinet"]').hidden) renderCabinet();
  if (!$('[data-view="event"]').hidden) renderEvent();
  if (!$('[data-view="communities"]').hidden) renderCatalog();
}
function renderSaved(){
  const list = EV.filter(e => saved.has(e.id));
  $('#savedGrid').innerHTML = list.map(savedCard).join('');
  $('#savedEmpty').hidden = list.length > 0;
  $('#savedCount').textContent = `В закладках: ${list.length}`;
}
// Клик по закладке перехватываем в фазе захвата, чтобы карточка не открывалась
document.addEventListener('click', ev => {
  const bm = ev.target.closest('[data-save]');
  if (!bm) return;
  ev.preventDefault(); ev.stopPropagation();
  toggleSave(Number(bm.dataset.save));
}, true);

