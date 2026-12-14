/* Заставка главной: фонарный столб с афишами раскручивается, искры разлетаются,
   афиши срываются и прилипают к экрану. Сцена собрана на CSS 3D и canvas без библиотек:
   афиши остаются обычными ссылками, поэтому без JS и при reduced motion коллаж работает так же. */
(function () {
  const hero = document.getElementById('lantern-hero');
  if (!hero) return;
  if (!hero.querySelector('.lp:not(.is-decor)')) { hero.classList.add('is-settled'); return; } // в базе нет будущих мероприятий
  const reduced = matchMedia('(prefers-reduced-motion: reduce)').matches;
  const canvas = hero.querySelector('.hero__sparks');
  const ctx = canvas.getContext('2d');
  const scene = hero.querySelector('.hero__scene');
  const head = hero.querySelector('.lantern-head');
  const poleEl = hero.querySelector('.pole-3d');
  const posters = [...hero.querySelectorAll('.lp')];
  const small = () => innerWidth < 640;
  const SPARK_CAP = small() ? 140 : 320;
  const COLORS = ['#ffd27a', '#ff9a4a', '#ff5fa8', '#9fe8ff', '#ffffff'];
  let raf = 0, sparks = [], running = false, W = 0, H = 0, poleTop = 0, poleBottom = 0;

  function size() {
    const dpr = Math.min(devicePixelRatio || 1, 2);
    W = hero.clientWidth; H = hero.clientHeight;
    canvas.width = W * dpr; canvas.height = H * dpr;
    ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
    poleTop = -H * .33; poleBottom = H * .56;
    head.style.marginTop = (poleTop - 205) + 'px';
  }

  function buildPole() {
    poleEl.textContent = '';
    const faces = 10, radius = 34;
    for (let i = 0; i < faces; i++) {
      const s = document.createElement('div');
      const a = i / faces * 360;
      s.className = 'pole-3d__strip';
      s.style.top = poleTop + 'px';
      s.style.height = (poleBottom - poleTop) + 'px';
      s.style.transform = `rotateY(${a}deg) translateZ(${radius}px)`;
      s.style.filter = `brightness(${.55 + .6 * Math.abs(Math.cos(a * Math.PI / 180))})`;
      poleEl.appendChild(s);
    }
  }

  /* Каждая афиша получает место на цилиндре: кольца снизу вверх, со сдвигом на полшага. */
  function mount() {
    const cols = small() ? 6 : 7;
    const R = small() ? 92 : 148;
    const box = hero.getBoundingClientRect();
    const list = posters.filter(el => el.offsetParent !== null);
    const scale = small() ? .48 : .54;
    const rowH = list[0].offsetHeight * scale * 1.05;
    const rows = Math.ceil(list.length / cols);
    const startY = H * .03 - (rows - 1) / 2 * rowH;
    const seats = list.map((_, i) => i).sort(() => Math.random() - .5);
    return list.map((el, n) => {
      const i = seats[n];
      el.style.transform = 'none';
      const home = el.getBoundingClientRect();
      const row = Math.floor(i / cols);
      const item = {
        el, shade: el.querySelector('.lp__shade'),
        decor: el.classList.contains('is-decor'),
        homeX: home.left - box.left + home.width / 2 - W / 2,
        homeY: home.top - box.top + home.height / 2 - H / 2,
        rest: parseFloat(getComputedStyle(el).getPropertyValue('--r')) || 0,
        theta: (i % cols + (row % 2) * .5) / cols * Math.PI * 2,
        poleY: startY + row * rowH,
        scale, R, free: false, stuck: false, x: 0, y: 0, z: 0, vx: 0, vy: 0, vz: 0, spin: 0, tilt: 0, t: 0,
      };
      return item;
    });
  }

  function spawn(x, y, n, power) {
    for (let i = 0; i < n && sparks.length < SPARK_CAP; i++) {
      const a = Math.random() * 6.283, v = (.4 + Math.random()) * power;
      sparks.push({ x, y, vx: Math.cos(a) * v, vy: Math.sin(a) * v - power * .25, life: 1, decay: .012 + Math.random() * .022, size: .8 + Math.random() * 2.1, color: COLORS[Math.random() * COLORS.length | 0] });
    }
  }

  function drawSparks(dt) {
    ctx.clearRect(0, 0, W, H);
    ctx.globalCompositeOperation = 'lighter';
    for (let i = sparks.length - 1; i >= 0; i--) {
      const s = sparks[i];
      s.vy += .045 * dt; s.vx *= .992; s.vy *= .992;
      const px = s.x, py = s.y;
      s.x += s.vx * dt; s.y += s.vy * dt; s.life -= s.decay * dt;
      if (s.life <= 0) { sparks[i] = sparks[sparks.length - 1]; sparks.pop(); continue; }
      ctx.globalAlpha = s.life;
      ctx.strokeStyle = s.color; ctx.lineWidth = s.size;
      ctx.beginPath(); ctx.moveTo(px, py); ctx.lineTo(s.x, s.y); ctx.stroke();
    }
    ctx.globalAlpha = 1;
    ctx.globalCompositeOperation = 'source-over';
  }

  function settle(items) {
    running = false;
    cancelAnimationFrame(raf);
    ctx.clearRect(0, 0, W, H);
    sparks = [];
    items.forEach(p => {
      p.el.style.transform = '';
      p.el.style.opacity = '';
      if (p.shade) p.shade.style.opacity = 0;
      if (p.decor) p.el.style.display = 'none';
    });
    hero.classList.remove('is-running');
    hero.classList.add('is-settled');
    hero.style.setProperty('--glow', .25);
    try { sessionStorage.setItem('akari.intro', '1'); } catch { /* приватный режим */ }
  }

  function run() {
    size();
    hero.classList.remove('is-settled');
    hero.classList.add('is-running');
    posters.forEach(p => { p.style.display = ''; p.style.opacity = ''; p.style.transition = ''; p.style.zIndex = ''; });
    buildPole();
    const items = mount();
    const real = items.filter(p => !p.decor);
    const SPIN_UP = 3200, FIRST_RELEASE = 2700, GAP = 150;
    let order = 0, angle = 0, last = performance.now(), start = last, finishedAt = 0, nextRelease = FIRST_RELEASE;
    let queue = real.slice();
    running = true;
    const skip = hero.querySelector('.hero__skip');
    skip.onclick = () => settle(items);

    function frame(now) {
      if (!running) return;
      const dtMs = Math.min(now - last, 50), dt = dtMs / 16.67, t = now - start;
      last = now;
      const k = Math.min(t / SPIN_UP, 1);
      const omega = finishedAt ? Math.max(.4, 12 * Math.exp(-(now - finishedAt) / 500)) : .25 + 11.75 * k * k * k;
      angle += omega * dtMs / 1000;
      poleEl.style.transform = `rotateY(${angle}rad)`;
      hero.style.setProperty('--glow', (.25 + .75 * (omega / 12)).toFixed(3));
      /* искры сходят с поверхности столба и усиливаются вместе с вращением */
      const emit = Math.floor(omega * .9 * dt);
      if (emit > 0) {
        const py = H / 2 + poleTop + Math.random() * (poleBottom - poleTop) * .85;
        spawn(W / 2 + (Math.random() - .5) * 180, py, emit, 1.2 + omega * .5);
      }
      /* срываем следующую афишу, когда она проходит лицевую сторону: летит прямо на зрителя */
      if (t > nextRelease && queue.length) {
        let idx = queue.findIndex(p => Math.cos(p.theta + angle) > .55);
        if (idx < 0 && t > nextRelease + 220) idx = 0;
        if (idx >= 0) {
          const p = queue.splice(idx, 1)[0], a = p.theta + angle;
          p.free = true; p.t = 0;
          /* касательная скорость: афиша слетает по инерции вращения */
          const v = omega * p.R / 60;
          p.vx = Math.cos(a) * v; p.vz = -Math.sin(a) * v; p.vy = -1.5;
          p.spin = a; p.tilt = 0; p.order = order++;
          nextRelease = t + GAP;
        }
      }
      let moving = 0;
      for (const p of items) {
        const a = p.theta + angle;
        if (!p.free) {
          p.x = Math.sin(a) * p.R; p.z = Math.cos(a) * p.R; p.y = p.poleY;
          const lit = .5 + .5 * Math.cos(a);
          const shade = (1 - lit) * .78;
          p.el.style.transform = `translate3d(${p.x - p.homeX}px, ${p.y - p.homeY}px, ${p.z}px) rotateY(${a}rad) rotateZ(${-p.rest}deg) scale3d(${p.scale}, ${p.scale}, 1)`;
          if (p.shade) p.shade.style.opacity = shade.toFixed(2);
          moving++;
          continue;
        }
        if (p.stuck) continue;
        moving++;
        p.t += dtMs;
        /* пружина к месту на экране с небольшой дугой через зрителя */
        const reach = Math.min(p.t / 780, 1), pull = .004 + .05 * reach * reach;
        const targetZ = reach < .55 ? 520 * Math.sin(reach / .55 * Math.PI / 2) : 520 * (1 - (reach - .55) / .45);
        p.vx += (p.homeX - p.x) * pull * dt; p.vy += (p.homeY - p.y) * pull * dt; p.vz += (targetZ - p.z) * .07 * dt;
        const damp = Math.pow(.84, dt);
        p.vx *= damp; p.vy *= damp; p.vz *= damp;
        p.x += p.vx * dt * 2; p.y += p.vy * dt * 2; p.z += p.vz * dt * 2;
        p.spin *= Math.pow(.88, dt);
        if (p.shade) p.shade.style.opacity = 0;
        const sc = p.scale + (1 - p.scale) * reach;
        p.el.style.transform = `translate3d(${p.x - p.homeX}px, ${p.y - p.homeY}px, ${p.z}px) rotateY(${p.spin}rad) rotateZ(${-p.rest * (1 - reach)}deg) scale3d(${sc}, ${sc}, 1)`;
        if (reach >= 1 && Math.hypot(p.x - p.homeX, p.y - p.homeY) < 16) {
          p.stuck = true;
          p.el.style.transform = '';
          p.el.style.zIndex = 6 + p.order;
          spawn(W / 2 + p.homeX, H / 2 + p.homeY, small() ? 8 : 16, 3);
          hero.classList.remove('shake'); void hero.offsetWidth; hero.classList.add('shake');
        }
      }
      if (!finishedAt && real.every(p => p.stuck)) {
        finishedAt = now;
        items.filter(p => p.decor).forEach(p => { p.el.style.transition = 'opacity .5s'; p.el.style.opacity = 0; });
      }
      drawSparks(dt);
      if (finishedAt && now - finishedAt > 700 || t > 11000) { settle(items); return; }
      raf = requestAnimationFrame(frame);
    }
    raf = requestAnimationFrame(frame);
  }

  /* Нажатие на лампу фонаря: вспышка света и сноп искр */
  const lamp = hero.querySelector('.hero__lamp');
  let burstRaf = 0, burstLast = 0;
  function burstLoop(now) {
    if (running) return;
    const dt = Math.min(now - burstLast, 50) / 16.67;
    burstLast = now;
    drawSparks(dt);
    if (sparks.length) burstRaf = requestAnimationFrame(burstLoop);
    else ctx.clearRect(0, 0, W, H);
  }
  if (lamp) lamp.addEventListener('click', () => {
    if (running) return;
    if (!W) size();
    const b = lamp.getBoundingClientRect(), h = hero.getBoundingClientRect();
    spawn(b.left - h.left + b.width / 2, b.top - h.top + b.height * .55, reduced ? 24 : (small() ? 70 : 130), 4.2);
    hero.style.setProperty('--glow', 1);
    setTimeout(() => hero.style.setProperty('--glow', .25), 650);
    lamp.classList.remove('is-lit'); void lamp.offsetWidth; lamp.classList.add('is-lit');
    cancelAnimationFrame(burstRaf);
    burstLast = performance.now();
    burstRaf = requestAnimationFrame(burstLoop);
  });

  addEventListener('resize', () => { if (!running) size(); });
  document.addEventListener('visibilitychange', () => { if (document.hidden && running) hero.querySelector('.hero__skip').click(); });
  hero.querySelector('.hero__replay').addEventListener('click', run);

  const seen = (() => { try { return sessionStorage.getItem('akari.intro'); } catch { return null; } })();
  const force = new URLSearchParams(location.search).has('intro');
  if (reduced || (seen && !force)) { hero.classList.add('is-settled'); size(); return; }
  run();
})();
