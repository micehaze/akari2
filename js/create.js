/* Создание карточки */
$('#cBudget').addEventListener('input', e => { $('#cBudgetOut').textContent = Number(e.target.value).toLocaleString('ru-RU') + ' ₽'; });
$('#createForm').addEventListener('submit', ev => {
  ev.preventDefault();
  if (!canCreate()) { toast('Создавать мероприятия могут только проверенные участники'); return; }
  let ok = true;
  const type = $('#cType').value, isOnline = type === 'online';
  const title = $('#cTitle').value.trim(), place = isOnline ? 'Онлайн' : $('#cPlace').value.trim();
  const linkEl = $('#cLink'), link = linkEl ? linkEl.value.trim() : '';
  const date = $('#cDate').value, from = $('#cFrom').value, to = $('#cTo').value;
  if (title.length < 10) { setErr('cTitleErr', 'Опишите мероприятие: не менее 10 символов'); ok = false; } else setErr('cTitleErr', '');
  if (!place) { setErr('cPlaceErr', 'Укажите локацию'); ok = false; } else setErr('cPlaceErr', '');
  if (isOnline && !/^https?:\/\//.test(link)) { setErr('cLinkErr', 'Укажите ссылку на беседу или созвон'); ok = false; }
  if (!date) { setErr('cDateErr', 'Выберите дату'); ok = false; } else setErr('cDateErr', '');
  if (!from || !to || to <= from) { setErr('cTimeErr', 'Время «до» должно быть позже «от»'); ok = false; } else setErr('cTimeErr', '');
  if (!ok) return;
  const entry = $('#cEntry').value;
  const seats = Number($('input[name=seats]:checked').value);
  const fields = {title, region: $('#cRegion').value, date, from, to, place,
    price: entry === 'paid' ? Number($('#cBudget').value) : 0, seats, tags: [$('#cTags').value],
    ltype: type, mapUrl: isOnline ? '' : $('#cMap').value.trim(), link: isOnline ? link : '', platform: isOnline ? platformPick : null, partner: isOnline || !venuePick ? null : venuePick.id};
  const cur = editId ? EV.find(x => x.id === editId) : null;
  if (cur) {
    if (seats < count(cur)) { toast('Мест не может быть меньше, чем уже записанных участников'); return; }
    Object.assign(cur, fields); // обновляем существующую карточку, новую не создаем
    editId = null;
    toast('Изменения сохранены (прототип)');
    location.hash = 'cabinet';
  } else {
    const nid = Date.now();
    EV.push({id: nid, color: 'amber', taken: 0, org: 'Вы', code: String(1000 + Math.floor(Math.random() * 9000)), ...fields});
    going.add(nid); // организатор — первый участник
    toast('Мероприятие создано (прототип)');
    location.hash = 'communities';
  }
});

