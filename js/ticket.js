/* Билет-письмо: превью того, что придёт на почту за 24 часа */
function ticketHTML(e){
  const t = ltypeOf(e);
  const p = e.partner ? PARTNER[e.partner] : null;
  const where = t === 'online'
    ? `<div class="tk-row"><span>Формат</span><b>Онлайн${e.platform ? ' · ' + esc(e.platform) : ''}</b></div>`
    : `<div class="tk-row"><span>Адрес</span><b>${esc(e.place)}</b></div>`;
  const action = t === 'online'
    ? (e.link
        ? `<a class="btn btn--amber btn--block" href="${esc(e.link)}" target="_blank" rel="noopener">Перейти в беседу / созвон</a>`
        : '<p class="muted">Ссылка на беседу появится здесь, когда организатор её добавит.</p>')
    : `<a class="btn btn--amber btn--block" href="${esc(mapUrl(e))}" target="_blank" rel="noopener">Открыть на Яндекс Картах</a>`;
  const coupon = p ? `<div class="coupon"><span class="coupon__tag">Купон от партнёра Akari</span><b class="coupon__title">${esc(p.name)}</b><p>${esc(p.perk)}</p><div class="coupon__code"><span>Промокод</span><code>AKARI-VIP</code></div><p class="muted" style="font-size:12px">Покажите код на кассе. Один купон на участника.</p></div>` : '';
  return `<div class="tk">
    <p class="tk-note">Письмо с деталями встречи и купоном отправлено на вашу почту</p>
    <h2>${esc(e.title)}</h2>
    <div class="tk-row"><span>Дата</span><b>${dateText(e.date)}</b></div>
    <div class="tk-row"><span>Время</span><b>${e.from}–${e.to}</b></div>
    ${where}
    ${action}
    ${coupon}
    <p class="muted tk-prev">Это превью письма: в боевом режиме оно придёт за 24 часа до начала, если наберётся 3 участника.</p>
  </div>`;
}
function openTicket(id){
  const e = EV.find(x => x.id === id);
  if (!e) return;
  if (!going.has(id)) { toast('Сначала запишитесь на встречу'); return; }
  $('#modalBody').innerHTML = ticketHTML(e);
  $('#modal').hidden = false;
  $('#modalClose').focus();
}

