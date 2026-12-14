/* Панель организатора: макет пустой карточки заполняется по мере ввода. Текст вставляется только через textContent. */
(function () {
  document.querySelectorAll('[data-editor]').forEach(form => {
    const card = form.querySelector('[data-pv]');
    if (!card) return;
    const pv = name => card.querySelector(`[data-pv="${name}"]`);
    const src = name => form.querySelector(`[data-pv-src="${name}"]`);
    const put = (name, value, max) => {
      const el = pv(name);
      if (!el) return;
      let text = (value || '').trim();
      if (max && text.length > max) text = text.slice(0, max).trimEnd() + '…';
      el.textContent = text || el.dataset.empty || '';
      el.classList.toggle('is-empty', !text);
    };
    const bind = (name, render) => {
      const input = src(name);
      if (!input) return;
      input.addEventListener('input', render);
      input.addEventListener('change', render);
    };

    bind('title', () => put('title', src('title').value, 160));
    bind('desc', () => put('desc', src('desc').value, 260));
    bind('place', () => put('place', src('place').value, 200));
    bind('time', () => put('time', src('time').value));
    bind('date', () => {
      const v = src('date').value, m = /^(\d{4})-(\d{2})-(\d{2})$/.exec(v);
      put('date', m ? new Date(+m[1], +m[2] - 1, +m[3]).toLocaleDateString('ru-RU', { day: 'numeric', month: 'long', year: 'numeric' }) : '');
    });
    bind('cat', () => {
      const sel = src('cat'), opt = sel.options[sel.selectedIndex];
      put('cat', sel.value ? opt.textContent : '');
      card.style.setProperty('--cat', (opt && opt.dataset.color) || '');
    });

    /* Постер: показываем выбранный файл сразу, до отправки формы */
    let objectUrl = null;
    bind('cover', () => {
      const file = src('cover').files[0], img = pv('cover');
      if (!img) return;
      if (objectUrl) URL.revokeObjectURL(objectUrl);
      if (file && file.type.startsWith('image/')) {
        objectUrl = URL.createObjectURL(file);
        img.src = objectUrl; img.hidden = false;
        img.parentElement.classList.remove('is-blank');
      }
    });

    /* Теги: отмеченные в списке плюс новые через запятую */
    const renderTags = () => {
      const box = pv('tags');
      if (!box) return;
      const names = [...form.querySelectorAll('[data-pv-tag]:checked')].map(i => i.dataset.pvTag);
      const extra = src('newtags') ? src('newtags').value.split(',').map(s => s.trim().replace(/^#/, '').toLowerCase()).filter(s => s.length >= 2) : [];
      box.textContent = '';
      [...new Set(names.concat(extra))].slice(0, 8).forEach(n => {
        const chip = document.createElement('span');
        chip.className = 'chip chip--mini';
        chip.textContent = '#' + n;
        box.append(chip);
      });
    };
    form.querySelectorAll('[data-pv-tag]').forEach(i => i.addEventListener('change', renderTags));
    bind('newtags', renderTags);

    ['title', 'desc', 'place', 'time', 'date', 'cat'].forEach(n => { const i = src(n); if (i) i.dispatchEvent(new Event('change')); });
    renderTags();
  });
})();
