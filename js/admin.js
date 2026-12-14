/* Админ-панель: типы локаций и партнёрские площадки */
function refreshLtypes(){
  const cur = $('#cType').value;
  $('#cType').innerHTML = LTYPES.map(t => `<option value="${t.id}">${esc(t.label)}</option>`).join('');
  if (LTYPES.some(t => t.id === cur)) $('#cType').value = cur;
  renderLtypeFilter();
}
function renderLtypeFilter(){
  $('#ltypeFilter').innerHTML = `<label><input type="radio" name="ltype" value="all" ${filt.ltype === 'all' ? 'checked' : ''}>Все типы</label>` + LTYPES.map(t => `<label><input type="radio" name="ltype" value="${t.id}" ${filt.ltype === t.id ? 'checked' : ''}>${esc(t.label)}</label>`).join('');
}
function renderAdmTypes(){
  $('#admTypeList').innerHTML = LTYPES.map(t => `<div class="partner"><div><strong>${esc(t.label)}</strong><p class="muted" style="font-size:13px">${t.id === 'online' ? 'Онлайн' : 'Офлайн'} · площадок-партнёров: ${(PARTNERS[t.id] || []).length}</p></div></div>`).join('');
}
function renderAdmPartners(){
  const types = LTYPES.filter(t => t.id !== 'online');
  $('#admPartnerList').innerHTML = types.map(t => {
    const list = PARTNERS[t.id] || [];
    return `<h3 style="margin:8px 0">${esc(t.label)}</h3>` + (list.length
      ? list.map(p => `<div class="partner"><div><strong>${esc(p.name)}</strong><p class="muted" style="font-size:13px">${esc(p.perk)}</p><a href="${esc(p.site)}" target="_blank" rel="noopener">${esc(p.site)}</a></div></div>`).join('')
      : '<p class="muted" style="font-size:14px">Площадок пока нет</p>');
  }).join('');
  $('#apType').innerHTML = types.map(t => `<option value="${t.id}">${esc(t.label)}</option>`).join('');
}
function showAdmTab(tab){
  const types = tab === 'types';
  $('#admTypes').hidden = !types;
  $('#admPartners').hidden = types;
  $('#admTabTypes').setAttribute('aria-pressed', String(types));
  $('#admTabPartners').setAttribute('aria-pressed', String(!types));
}
function renderAdmin(){ renderAdmTypes(); renderAdmPartners(); }
$('#admTabTypes').addEventListener('click', () => showAdmTab('types'));
$('#admTabPartners').addEventListener('click', () => showAdmTab('partners'));
$('#admTypeForm').addEventListener('submit', ev => {
  ev.preventDefault();
  const name = $('#admTypeName').value.trim();
  if (name.length < 2) { setErr('admTypeErr', 'Название: не менее 2 символов'); return; }
  if (LTYPES.some(t => t.label.toLowerCase() === name.toLowerCase())) { setErr('admTypeErr', 'Такой тип уже есть'); return; }
  const id = 'lt' + Date.now();
  LTYPES.push({id, label: name});
  PARTNERS[id] = [];
  setErr('admTypeErr', '');
  $('#admTypeName').value = '';
  refreshLtypes(); renderAdmTypes(); renderAdmPartners();
  toast('Тип добавлен: ' + name);
});
$('#admPartnerForm').addEventListener('submit', ev => {
  ev.preventDefault();
  const name = $('#apName').value.trim(), type = $('#apType').value, site = $('#apSite').value.trim();
  const addr = $('#apAddr').value.trim(), perk = $('#apPerk').value.trim();
  let ok = true;
  if (name.length < 2) { setErr('apNameErr', 'Укажите название площадки'); ok = false; } else setErr('apNameErr', '');
  if (!/^https?:\/\/\S+$/.test(site)) { setErr('apSiteErr', 'Сайт должен начинаться с https://'); ok = false; } else setErr('apSiteErr', '');
  if (addr.length < 5) { setErr('apAddrErr', 'Укажите адрес площадки'); ok = false; } else setErr('apAddrErr', '');
  if (perk.length < 3) { setErr('apPerkErr', 'Опишите купон или выгоду'); ok = false; } else setErr('apPerkErr', '');
  if (!ok) return;
  const p = {id: 'p' + Date.now(), name, addr, perk, site};
  PARTNERS[type] = PARTNERS[type] || [];
  PARTNERS[type].push(p);
  PARTNER[p.id] = p;
  ['apName', 'apSite', 'apAddr', 'apPerk'].forEach(i => $('#' + i).value = '');
  renderAdmPartners(); renderAdmTypes(); renderVenue();
  toast('Площадка добавлена: ' + name);
});
$('#adminToggle').addEventListener('click', () => {
  isAdmin = !isAdmin;
  renderHeader();
  toast(isAdmin ? 'Демо-режим админа включён' : 'Демо-режим админа выключен');
  if (!isAdmin && !$('[data-view="admin"]').hidden) location.hash = 'index';
});
refreshLtypes();

