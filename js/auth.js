/* Вход и регистрация */
function setErr(id, msg){ $('#'+id).textContent = msg; }
function renderAuth(){
  const reg = authMode === 'register';
  $('#authTitle').textContent = reg ? 'Регистрация' : 'Вход';
  $('#authSubmit').textContent = reg ? 'Зарегистрироваться' : 'Войти';
  $('#nickField').hidden = !reg;
  $('#pass2Field').hidden = !reg;
  $('#authSwitch').innerHTML = reg
    ? 'Уже есть аккаунт? <button type="button" id="toLogin">Войти</button>'
    : 'Нет аккаунта? <button type="button" id="toReg">Зарегистрироваться</button>';
  const sw = $('#toLogin') || $('#toReg');
  sw.addEventListener('click', () => { location.hash = reg ? 'login' : 'register'; });
  ['nickErr','mailErr','passErr','pass2Err'].forEach(i => setErr(i, ''));
}
$('#authForm').addEventListener('submit', ev => {
  ev.preventDefault();
  let ok = true;
  const nick = $('#nick').value.trim(), mail = $('#mail').value.trim(), pass = $('#pass').value, pass2 = $('#pass2').value;
  const mailOk = /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(mail);
  if (!mailOk) { setErr('mailErr', 'Введите email в формате name@site.ru'); ok = false; } else setErr('mailErr', '');
  if (authMode === 'register') {
    if (!/^[\p{L}\p{N}_]{3,20}$/u.test(nick)) { setErr('nickErr', 'От 3 до 20 символов: буквы, цифры и _'); ok = false; } else setErr('nickErr', '');
    if (pass.length < 8) { setErr('passErr', 'Пароль: не менее 8 символов'); ok = false; } else setErr('passErr', '');
    if (pass2 !== pass) { setErr('pass2Err', 'Пароли не совпадают'); ok = false; } else setErr('pass2Err', '');
  } else {
    if (pass.length < 6) { setErr('passErr', 'Пароль: не менее 6 символов'); ok = false; } else setErr('passErr', '');
  }
  if (!ok) return;
  isAuthed = true;
  renderHeader();
  toast(authMode === 'register' ? 'Аккаунт создан (прототип)' : 'Вход выполнен (прототип)');
  location.hash = afterAuth || 'cabinet';
  afterAuth = '';
});

