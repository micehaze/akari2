/* Клиентская валидация: читает атрибуты data-val-*, которые ASP.NET генерирует из DataAnnotations.
   Сервер проверяет всё повторно, здесь только быстрый отклик. */
(function () {
  function rule(input) {
    const d = input.dataset, v = input.value;
    if (!('val' in d)) return '';
    if (input.type === 'radio') {
      const on = input.form.querySelector(`input[name="${input.name}"]:checked`);
      return on ? '' : d.valRequired || '';
    }
    if ('valRequired' in d && !v.trim()) return d.valRequired;
    if (!v) return '';
    if ('valLength' in d) {
      if (d.valLengthMin && v.length < +d.valLengthMin) return d.valLength;
      if (d.valLengthMax && v.length > +d.valLengthMax) return d.valLength;
    }
    if ('valEmail' in d && !/^[^@\s]+@[^@\s]+$/.test(v)) return d.valEmail;
    if ('valRegex' in d && !new RegExp(d.valRegexPattern).test(v)) return d.valRegex;
    if ('valRange' in d) {
      const n = +v;
      if (Number.isNaN(n) || n < +d.valRangeMin || n > +d.valRangeMax) return d.valRange;
    }
    if ('valEqualto' in d) {
      const other = input.form.querySelector(`[name="${d.valEqualtoOther.replace('*.', '')}"]`);
      if (other && other.value !== v) return d.valEqualto;
    }
    return '';
  }
  function show(input) {
    const msg = rule(input);
    const slot = input.form.querySelector(`[data-valmsg-for="${input.name}"]`);
    input.classList.toggle('input-validation-error', !!msg);
    input.setAttribute('aria-invalid', msg ? 'true' : 'false');
    if (slot) {
      slot.textContent = msg;
      slot.classList.toggle('field-validation-error', !!msg);
      slot.classList.toggle('field-validation-valid', !msg);
    }
    return !msg;
  }
  document.querySelectorAll('form[data-validate]').forEach(form => {
    const inputs = () => [...form.querySelectorAll('[data-val="true"]')];
    inputs().forEach(i => i.addEventListener('blur', () => show(i)));
    form.addEventListener('submit', e => {
      const bad = inputs().filter(i => !show(i));
      if (bad.length) { e.preventDefault(); bad[0].focus(); }
    });
  });
})();
