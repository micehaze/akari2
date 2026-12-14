/* Общие скрипты: часы, меню, появление при прокрутке, модальные окна, галерея, запись на мероприятие. */
document.documentElement.classList.add('js');
(function () {
  const $$ = (s, r = document) => [...r.querySelectorAll(s)];

  /* Часы панели задач */
  const clock = document.querySelector('[data-clock]');
  if (clock) {
    const tick = () => clock.textContent = new Date().toLocaleTimeString('ru-RU', { hour: '2-digit', minute: '2-digit' });
    tick(); setInterval(tick, 20000);
  }

  /* Мобильное меню «Пуск» */
  const start = document.querySelector('.taskbar__start'), nav = document.getElementById('site-nav');
  if (start && nav) {
    start.addEventListener('click', e => {
      e.stopPropagation();
      start.setAttribute('aria-expanded', nav.classList.toggle('is-open'));
    });
    document.addEventListener('click', e => {
      if (!nav.contains(e.target)) { nav.classList.remove('is-open'); start.setAttribute('aria-expanded', 'false'); }
    });
  }

  /* Появление при прокрутке */
  const reveals = $$('.reveal');
  if ('IntersectionObserver' in window) {
    const io = new IntersectionObserver(entries => entries.forEach(en => {
      if (en.isIntersecting) { en.target.classList.add('is-in'); io.unobserve(en.target); }
    }), { rootMargin: '0px 0px -8% 0px' });
    reveals.forEach(el => io.observe(el));
  } else reveals.forEach(el => el.classList.add('is-in'));

  /* Модальные окна */
  let lastFocus = null;
  const closeModal = m => { m.classList.remove('is-open'); if (lastFocus) lastFocus.focus(); };
  const openModal = (m, from) => {
    lastFocus = from || document.activeElement;
    m.classList.add('is-open');
    const focusable = m.querySelector('a, button');
    if (focusable) focusable.focus();
  };
  /* Делегирование: кнопки, нарисованные позже (календарь), тоже открывают окно */
  document.addEventListener('click', e => {
    const b = e.target.closest('[data-open-modal]');
    if (!b) return;
    e.preventDefault();
    const m = document.getElementById(b.dataset.openModal);
    if (m) openModal(m, b);
  });
  $$('.modal').forEach(m => m.addEventListener('click', e => {
    if (e.target === m || e.target.closest('[data-close-modal]')) closeModal(m);
  }));
  /* Tab не выходит за пределы открытого окна */
  document.addEventListener('keydown', e => {
    if (e.key !== 'Tab') return;
    const box = document.querySelector('.modal.is-open, .lightbox.is-open');
    if (!box) return;
    const items = $$('a[href], button:not([disabled]), input, select, textarea', box).filter(n => n.offsetParent !== null);
    if (!items.length) return;
    const first = items[0], last = items[items.length - 1];
    if (!box.contains(document.activeElement)) { e.preventDefault(); first.focus(); }
    else if (e.shiftKey && document.activeElement === first) { e.preventDefault(); last.focus(); }
    else if (!e.shiftKey && document.activeElement === last) { e.preventDefault(); first.focus(); }
  });
  document.addEventListener('keydown', e => {
    if (e.key !== 'Escape') return;
    $$('.modal.is-open').forEach(closeModal);
    closeLightbox();
  });

  /* Подтверждение удаления в виде системного окна */
  const confirmBox = document.getElementById('confirm-modal');
  if (confirmBox) {
    let pending = null;
    $$('form[data-confirm]').forEach(f => f.addEventListener('submit', e => {
      if (pending === f) return;
      e.preventDefault();
      pending = null;
      confirmBox.querySelector('[data-confirm-text]').textContent = f.dataset.confirm;
      confirmBox.querySelector('[data-confirm-yes]').onclick = () => { pending = f; f.requestSubmit(); };
      openModal(confirmBox, e.submitter);
    }));
  }

  /* Галерея */
  const lb = document.getElementById('lightbox');
  let shots = [], index = 0;
  function show(i) {
    index = (i + shots.length) % shots.length;
    lb.querySelector('img').src = shots[index].src;
    lb.querySelector('img').alt = shots[index].caption;
    lb.querySelector('[data-lb-caption]').textContent = shots[index].caption;
    lb.querySelector('[data-lb-count]').textContent = `${index + 1} / ${shots.length}`;
  }
  function closeLightbox() { if (lb) lb.classList.remove('is-open'); }
  if (lb) {
    const btns = $$('[data-shot]');
    shots = btns.map(b => ({ src: b.dataset.shot, caption: b.dataset.caption || '' }));
    btns.forEach((b, i) => b.addEventListener('click', () => { show(i); lb.classList.add('is-open'); lb.querySelector('[data-lb-next]').focus(); }));
    lb.querySelector('[data-lb-prev]').addEventListener('click', () => show(index - 1));
    lb.querySelector('[data-lb-next]').addEventListener('click', () => show(index + 1));
    /* Свайп влево и вправо на телефоне листает фото */
    let touchX = null;
    lb.addEventListener('touchstart', e => { touchX = e.touches.length === 1 ? e.touches[0].clientX : null; }, { passive: true });
    lb.addEventListener('touchend', e => {
      if (touchX === null) return;
      const dx = e.changedTouches[0].clientX - touchX;
      touchX = null;
      if (Math.abs(dx) > 45) show(index + (dx < 0 ? 1 : -1));
    }, { passive: true });
    lb.querySelector('[data-lb-close]').addEventListener('click', closeLightbox);
    lb.addEventListener('click', e => { if (e.target === lb) closeLightbox(); });
    document.addEventListener('keydown', e => {
      if (!lb.classList.contains('is-open')) return;
      if (e.key === 'ArrowLeft') show(index - 1);
      if (e.key === 'ArrowRight') show(index + 1);
    });
  }

  /* Всплывающее сообщение */
  window.akariToast = function (text, ok = true) {
    $$('.toast').forEach(t => t.remove());
    const box = document.createElement('div');
    box.className = 'toast win ' + (ok ? 'win--ice' : 'win--pink');
    box.setAttribute('role', 'status');
    const bar = document.createElement('div'); bar.className = 'win__bar'; bar.textContent = ok ? 'Сообщение' : 'Ошибка';
    const body = document.createElement('div'); body.className = 'win__body'; body.textContent = text;
    box.append(bar, body); document.body.append(box);
    setTimeout(() => box.remove(), 4500);
  };
  $$('[data-flash]').forEach(el => window.akariToast(el.dataset.flash, el.dataset.ok === '1'));
})();

/* Запись и отмена через jQuery AJAX. Без JS те же формы работают обычным POST. */
if (window.jQuery) jQuery(function ($) {
  const token = $('#af-token input[name="__RequestVerificationToken"]').val();
  $(document).on('submit', '.js-signup', function (e) {
    e.preventDefault();
    const form = $(this), box = form.closest('.signup'), btn = form.find('button').prop('disabled', true);
    $.ajax({ url: form.attr('action'), method: 'POST', headers: { RequestVerificationToken: token, 'X-Requested-With': 'XMLHttpRequest' } })
      .done(r => {
        box.find('[data-count]').text(r.count);
        box.find('[data-state="in"]').prop('hidden', !r.registered);
        box.find('[data-state="out"]').prop('hidden', r.registered);
        window.akariToast(r.message);
      })
      .fail(x => {
        if (x.status === 401) { location.href = '/Account/Login?returnUrl=' + encodeURIComponent(location.pathname); return; }
        window.akariToast((x.responseJSON && x.responseJSON.message) || 'Связь потеряна. Попробуйте ещё раз.', false);
      })
      .always(() => btn.prop('disabled', false));
  });

  /* Кнопки карточек: «+» записывает и отменяет запись, «♥» добавляет в избранное.
     Одна и та же встреча может стоять на странице несколько раз: обновляем все её карточки. */
  function paint(id, act, on) {
    $('.cardacts[data-meeting="' + id + '"] .js-act[data-act="' + act + '"]').each(function () {
      const form = $(this), btn = form.find('button');
      btn.toggleClass('is-on', on).attr('aria-pressed', on ? 'true' : 'false');
      if (act === 'join') {
        btn.text(on ? '✓' : '+').attr('title', on ? 'Вы записаны. Нажмите, чтобы отменить' : 'Записаться');
        form.attr('action', on ? form.data('leave') : form.data('join'));
      } else {
        btn.attr('title', on ? 'Убрать из избранного' : 'В избранное');
      }
    });
  }
  $(document).on('submit', '.js-act', function (e) {
    e.preventDefault();
    const form = $(this), act = form.data('act'), id = form.closest('[data-meeting]').data('meeting');
    const btn = form.find('button').prop('disabled', true);
    $.ajax({ url: form.attr('action'), method: 'POST', headers: { RequestVerificationToken: token, 'X-Requested-With': 'XMLHttpRequest' } })
      .done(r => {
        if (act === 'join') paint(id, 'join', !!r.registered);
        else paint(id, 'fav', !!r.favorite);
        $('[data-fav-count]').each(function () {
          const n = parseInt($(this).text(), 10) || 0;
          if (act === 'fav') $(this).text(Math.max(0, n + (r.favorite ? 1 : -1)));
        });
        window.akariToast(r.message);
      })
      .fail(x => {
        if (x.status === 401) { location.href = '/Account/Login?returnUrl=' + encodeURIComponent(location.pathname + location.search); return; }
        window.akariToast((x.responseJSON && x.responseJSON.message) || 'Связь потеряна. Попробуйте ещё раз.', false);
      })
      .always(() => btn.prop('disabled', false));
  });
});
