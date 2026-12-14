/* Экран, с которого открыли карточку: кнопка «Назад» вернёт именно туда */
let previousPage = null;
function openEvent(id){
  currentId = id;
  const here = location.hash.slice(1) || 'index';
  // Переход между карточками внутри события (например, «Похожие») не меняет исходный экран
  if (here !== 'event') previousPage = here;
  if (location.hash === '#event') route(); else location.hash = 'event';
}

function route(){
  let h = location.hash.slice(1) || 'index';
  const map = {index:'index', communities:'communities', event:'event', create:'create', cabinet:'cabinet', saved:'saved', admin:'admin', login:'auth', register:'auth'};
  // Админ-панель доступна только в демо-режиме админа
  if (h === 'admin' && !isAdmin) { toast('Включите демо-режим админа в шапке'); location.hash = 'index'; return; }
  // Сохранёнки доступны только вошедшим
  if (h === 'saved' && !isAuthed) { afterAuth = '#saved'; toast('Войдите в аккаунт, чтобы открыть закладки'); location.hash = 'login'; return; }
  if (!map[h]) h = 'index';
  // Личный кабинет открывается только после входа; гостя отправляем на вход
  if (h === 'cabinet' && !isAuthed) { afterAuth = '#cabinet'; toast('Войдите, чтобы открыть личный кабинет'); location.hash = 'login'; return; }
  // Вошедший не должен попадать на формы входа
  if ((h === 'login' || h === 'register') && isAuthed) { location.hash = 'cabinet'; return; }
  const view = map[h];
  renderHeader();
  $$('[data-view]').forEach(s => s.hidden = s.dataset.view !== view);
  if (view === 'auth') { authMode = h === 'login' ? 'login' : 'register'; renderAuth(); }
  if (view === 'index') runAkari();
  if (view === 'communities') renderCatalog();
  if (view === 'event') renderEvent();
  if (view === 'cabinet') renderCabinet();
  if (view === 'saved') renderSaved();
  if (view === 'admin') renderAdmin();
  if (view !== 'create') editId = null;
  if (view === 'create') { renderCreate(); fillForm(editId ? EV.find(x => x.id === editId) : null); }
  $$('[data-nav]').forEach(a => a.classList.toggle('is-active', a.dataset.nav === h));
  window.scrollTo(0, 0);
}

/* Шапка и футер: гостю показываем вход и регистрацию, вошедшему - личный кабинет */
function renderHeader(){
  $$('.guest-only').forEach(el => el.hidden = isAuthed);
  $$('.auth-only').forEach(el => el.hidden = !isAuthed);
  $('#adminBtn').hidden = !isAdmin;
  $('#adminToggle').textContent = isAdmin ? 'Демо: админ вкл' : 'Демо: режим админа';
}

function toast(msg){
  const t = $('#toast');
  t.textContent = msg; t.hidden = false;
  clearTimeout(t._t); t._t = setTimeout(() => t.hidden = true, 2600);
}

/* Гостям нельзя сохранять: отправляем на вход и возвращаем обратно после него */
function requireAuth(msg = 'Войдите в аккаунт, чтобы сохранять мероприятия'){
  if (isAuthed) return true;
  afterAuth = (location.hash && !['#login','#register'].includes(location.hash)) ? location.hash : '#event';
  toast(msg);
  location.hash = 'login';
  return false;
}

