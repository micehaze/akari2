/* Рисует QR-код из атрибута data-qr в SVG. Библиотека: wwwroot/lib/qrcode (MIT, Kazuhiko Arase). */
(function () {
  if (!window.AkariQR) return;
  const NS = 'http://www.w3.org/2000/svg';
  document.querySelectorAll('[data-qr]').forEach(box => {
    const qr = new window.AkariQR(-1, window.AkariQRLevel.M);
    qr.addData(box.dataset.qr);
    qr.make();
    const n = qr.getModuleCount(), quiet = 2, size = n + quiet * 2;
    const svg = document.createElementNS(NS, 'svg');
    svg.setAttribute('viewBox', `0 0 ${size} ${size}`);
    svg.setAttribute('shape-rendering', 'crispEdges');
    svg.setAttribute('aria-hidden', 'true');
    const bg = document.createElementNS(NS, 'rect');
    bg.setAttribute('width', size); bg.setAttribute('height', size); bg.setAttribute('fill', '#fff');
    svg.append(bg);
    let d = '';
    for (let r = 0; r < n; r++) for (let c = 0; c < n; c++) if (qr.isDark(r, c)) d += `M${c + quiet} ${r + quiet}h1v1h-1z`;
    const path = document.createElementNS(NS, 'path');
    path.setAttribute('d', d); path.setAttribute('fill', '#14101f');
    svg.append(path);
    box.textContent = ''; box.append(svg);
  });
})();
