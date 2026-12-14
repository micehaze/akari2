/* Лантерна: вращение, карусель афиш и раздача рекомендаций */
const reduceMotion = matchMedia('(prefers-reduced-motion: reduce)').matches;
const SPIN_MS = 2600;
let akariRun = 0;
const shuffle = a => { const b = a.slice(); for (let i = b.length-1; i > 0; i--) { const j = Math.floor(Math.random()*(i+1)); [b[i], b[j]] = [b[j], b[i]]; } return b; };
const posterHTML = e => `<div class="ph ph--${e.color}"><span>${esc(e.title)}</span></div>`;
const slots = () => [...$$('#sideLeft .slot'), ...$$('#sideRight .slot')];
function fillSlot(slot, e){ slot.innerHTML = card(e); slot.classList.remove('is-in'); void slot.offsetWidth; slot.classList.add('is-in'); }

async function runAkari(){
  const run = ++akariRun;
  const ring = $('#ring'), lantern = $('#lantern');
  const pool = shuffle(EV);
  const items = Array.from({length: 10}, (_, i) => pool[i % pool.length]);
  ring.innerHTML = items.map((e, i) => `<div class="ring__item" data-open="${e.id}" style="--a:${i*36}deg">${posterHTML(e)}</div>`).join('');
  slots().forEach(s => { s.innerHTML = ''; s.classList.remove('is-in'); });
  // Четыре афиши, которые сейчас видны спереди (угол близок к 0°)
  const front = [...items.keys()].sort((a, b) => Math.cos(b*36*Math.PI/180) - Math.cos(a*36*Math.PI/180)).slice(0, 4);
  const picks = front.map(i => items[i]);
  if (reduceMotion) { ring.innerHTML = ''; lantern.classList.remove('is-on'); slots().forEach((s, k) => fillSlot(s, picks[k])); return; }
  lantern.classList.add('is-on');
  const spin = ring.animate([{transform: 'rotateY(0deg)'}, {transform: 'rotateY(720deg)'}], {duration: SPIN_MS, easing: 'cubic-bezier(.2,.7,.2,1)'});
  lantern.animate([{transform: 'rotateY(0deg)'}, {transform: 'rotateY(1080deg)'}], {duration: SPIN_MS, easing: 'ease-in-out'});
  await spin.finished.catch(() => {});
  if (run !== akariRun) return;
  // Афиши отрываются от кольца и летят на боковые места
  const ringEls = $$('.ring__item', ring);
  const flights = front.map((idx, k) => {
    const from = ringEls[idx].getBoundingClientRect();
    const to = slots()[k].getBoundingClientRect();
    const c = document.createElement('div');
    c.className = 'fly';
    c.style.cssText = `left:${from.left}px;top:${from.top}px;width:${from.width}px;height:${from.height}px`;
    c.innerHTML = posterHTML(picks[k]);
    document.body.appendChild(c);
    const dx = to.left - from.left, dy = to.top - from.top;
    const anim = c.animate([
      {transform: 'translate(0px,0px) scale(1,1)'},
      {transform: `translate(${dx}px,${dy}px) scale(${to.width/from.width},${to.height/from.height})`}
    ], {duration: 900, delay: k*140, easing: 'cubic-bezier(.3,.8,.3,1)', fill: 'forwards'});
    return {c, anim};
  });
  const ringFade = ring.animate([{opacity: 1}, {opacity: 0}], {duration: 500, fill: 'forwards'});
  lantern.classList.remove('is-on');
  await Promise.all([ringFade.finished, ...flights.map(f => f.anim.finished)]).catch(() => {});
  flights.forEach(f => f.c.remove());
  ringFade.cancel();
  ring.innerHTML = '';
  if (run !== akariRun) return;
  flights.forEach((f, k) => fillSlot(slots()[k], picks[k]));
}

