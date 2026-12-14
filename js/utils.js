const $ = (s, r=document) => r.querySelector(s);
const $$ = (s, r=document) => [...r.querySelectorAll(s)];
const esc = s => String(s).replace(/[&<>"']/g, c => ({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
const count = e => e.taken + (e.org === 'Вы' || (isAuthed && going.has(e.id)) ? 1 : 0);
const free = e => e.seats - count(e);
const plural = n => (n%10===1 && n%100!==11) ? 'место' : ([2,3,4].includes(n%10) && ![12,13,14].includes(n%100)) ? 'места' : 'мест';
const seatsText = e => free(e) > 0 ? `Осталось ${free(e)} ${plural(free(e))}` : 'Мест нет';
const priceText = p => p ? p.toLocaleString('ru-RU') + ' ₽' : '0 ₽';
const dateText = s => new Date(s+'T00:00:00').toLocaleDateString('ru-RU',{day:'numeric',month:'long',year:'numeric'});
const ymd = d => d.getFullYear()+'-'+String(d.getMonth()+1).padStart(2,'0')+'-'+String(d.getDate()).padStart(2,'0');

function card(e){
  const on = isAuthed && saved.has(e.id);
  return `<div class="card ev" data-open="${e.id}">
    <div class="ph ph--${e.color}" style="aspect-ratio:4/3;position:relative">Фото<button class="bm ${on ? 'is-on' : ''}" type="button" data-save="${e.id}" aria-pressed="${on}" aria-label="${on ? 'Убрать из сохраненных' : 'Сохранить'}">${on ? '♥' : '♡'}</button></div>
    <div class="ev__body">
      <div class="ev__top"><span class="badge">${priceText(e.price)}</span><span class="muted" style="font-size:13px">${esc(REG[e.region])}</span></div>
      <h3>${esc(e.title)}</h3>
      <p class="meta">${dateText(e.date)}, ${e.from}–${e.to}</p>
      <p class="meta">${seatsText(e)} · ${count(e)}/${e.seats}</p>
      ${locBadge(e)}
      ${availBadge(e)}
      <p class="meta">${e.tags.map(t => '#' + esc(t)).join(' ')}</p>
    </div></div>`;
}

