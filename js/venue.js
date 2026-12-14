/* Тип локации: бейджи, подсказки и форма */
function locBadge(e){
  const t = ltypeOf(e);
  if (t === 'online') return `<span class="tag">Онлайн${e.platform ? ' · ' + esc(e.platform) : ''}</span>`;
  const p = e.partner && PARTNER[e.partner];
  return p ? `<span class="tag">Партнёр Akari · ${esc(p.name)}</span>` : '';
}
function renderPlace(e){
  const t = ltypeOf(e), isIn = isAuthed && going.has(e.id);
  const p = e.partner ? PARTNER[e.partner] : null;
  $('#evPartnerLbl').hidden = !p;
  $('#evPartner').hidden = !p;
  if (p) $('#evPartner').innerHTML = `<a href="${esc(p.site)}" target="_blank" rel="noopener">${esc(p.name)} ↗</a>`;
  if (t === 'online') {
    const link = isIn && e.link
      ? `<br><a href="${esc(e.link)}" target="_blank" rel="noopener">Ссылка на беседу или созвон</a>`
      : '<br><span class="muted" style="font-weight:500">Ссылка появится после записи</span>';
    $('#evPlace').innerHTML = `Онлайн${e.platform ? ' · ' + esc(e.platform) : ''}` + link;
  } else {
    $('#evPlace').innerHTML = `${esc(e.place)}<br><a href="${esc(mapUrl(e))}" target="_blank" rel="noopener">Открыть на карте</a>`;
  }
}
/* Форма: блок площадок-партнёров или платформ по типу локации */
function renderVenue(){
  const t = $('#cType').value;
  const box = $('#venueBox');
  $('#addrBox').hidden = t === 'online';
  const prevLink = $('#cLink') ? $('#cLink').value : '';
  if (t === 'online') {
    box.innerHTML = `<div class="field"><span class="label">Платформа</span><div class="pills">${PLATFORMS.map(p => `<button class="pill ${platformPick === p ? 'is-on' : ''}" type="button" data-platform="${esc(p)}">${esc(p)}</button>`).join('')}</div></div><div class="field"><label for="cLink">Ссылка на беседу или созвон</label><input id="cLink" placeholder="https://..."><span class="err" id="cLinkErr"></span></div>`;
    $('#cLink').value = prevLink;
    return;
  }
  const pool = PARTNERS[t] || [];
  box.innerHTML = `<div class="field"><span class="label">Площадки-партнёры Akari</span><div class="partner-list">${pool.length ? pool.map(p => `<div class="partner ${venuePick && venuePick.id === p.id ? 'is-on' : ''}"><div><strong>${esc(p.name)}</strong><p class="muted" style="font-size:13px">${esc(p.perk)}</p><a href="${esc(p.site)}" target="_blank" rel="noopener">Сайт партнёра ↗</a></div><button class="btn" type="button" data-pick="${p.id}">${venuePick && venuePick.id === p.id ? 'Выбрана' : 'Выбрать площадку'}</button></div>`).join('') : '<p class="muted" style="font-size:14px">Площадок-партнёров в этой категории пока нет. Укажите адрес вручную.</p>'}</div></div>`;
}
$('#cType').innerHTML = LTYPES.map(t => `<option value="${t.id}">${esc(t.label)}</option>`).join('');
$('#cType').addEventListener('change', () => { venuePick = null; platformPick = null; renderVenue(); });
$('#cPlace').addEventListener('input', () => { if (venuePick) { venuePick = null; renderVenue(); } });
$('#venueBox').addEventListener('click', ev => {
  const pick = ev.target.closest('[data-pick]');
  if (pick) {
    const p = PARTNER[pick.dataset.pick];
    venuePick = p;
    $('#cPlace').value = p.addr;
    $('#cMap').value = 'https://yandex.ru/maps/?text=' + encodeURIComponent(p.addr);
    renderVenue();
    toast('Площадка выбрана: ' + p.name);
    return;
  }
  const pl = ev.target.closest('[data-platform]');
  if (pl) { platformPick = pl.dataset.platform; renderVenue(); }
});

