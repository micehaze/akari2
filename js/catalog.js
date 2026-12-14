/* Главная */
$('#randomBtn').addEventListener('click', () => runAkari());

/* Каталог */
function passes(e){
  if (region !== 'all' && e.region !== region) return false;
  if (filt.from && e.date < filt.from) return false;
  if (filt.to && e.date > filt.to) return false;
  if (filt.avail === 'free' && !availOpen(e)) return false;
  if (filt.avail === 'full' && availOpen(e)) return false;
  if (filt.price === 'free' && e.price > 0) return false;
  if (filt.price === 'paid' && e.price === 0) return false;
  if (filt.ltype !== 'all' && ltypeOf(e) !== filt.ltype) return false;
  return true;
}
function renderCatalog(){
  const focusId = feedFocus; feedFocus = null;
  const list = EV.filter(passes);
  const fi = list.findIndex(e => e.id === focusId);
  if (fi > 0) list.unshift(...list.splice(fi, 1));
  $('#catCount').textContent = `Найдено: ${list.length}` + (fi >= 0 ? ' · лента начинается с выбранного мероприятия' : '');
  $('#catGrid').innerHTML = list.length ? list.map(card).join('') : '<p class="empty" style="grid-column:1/-1">Ничего не найдено. Сбросьте фильтры.</p>';
  $$('#regionPills [data-region]').forEach(b => b.setAttribute('aria-pressed', String(b.dataset.region === region)));
}
$('#regionPills').addEventListener('click', ev => {
  const b = ev.target.closest('[data-region]'); if (!b) return;
  region = b.dataset.region; renderCatalog();
});
$('#filterToggle').addEventListener('click', () => {
  const f = $('#filters'); f.hidden = !f.hidden;
  $('#filterToggle').setAttribute('aria-expanded', String(!f.hidden));
});
$('#fApply').addEventListener('click', () => {
  filt = {
    from: $('#fFrom').value, to: $('#fTo').value,
    avail: $('input[name=avail]:checked').value,
    price: $('input[name=price]:checked').value,
    ltype: $('input[name=ltype]:checked').value
  };
  renderCatalog();
});
$('#fReset').addEventListener('click', () => {
  filt = {from:'', to:'', avail:'all', price:'all', ltype:'all'};
  $('#fFrom').value = ''; $('#fTo').value = '';
  $('input[name=ltype][value=all]').checked = true;
  $('input[name=avail][value=all]').checked = true;
  $('input[name=price][value=all]').checked = true;
  renderCatalog();
});

