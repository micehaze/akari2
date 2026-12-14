// Логотип возвращает на главную и перезапускает лантерну, если та уже открыта
$$('a.logo[href="#index"]').forEach(a => a.addEventListener('click', ev => {
  if (location.hash === '' || location.hash === '#index') { ev.preventDefault(); runAkari(); }
}));

// Описания мероприятий по id
const DESC = {
  1: 'Встречаемся в кафе, болтаем о к-поп и смотрим арт-фестиваль. Приходите с своим любимым альбомом.',
  2: 'Вечер премьер сезона с обсуждением: смотрим первые серии и делимся впечатлениями.',
  3: 'Вводный урок по пекинской опере онлайн: разбираем маски, жесты и первые арии. Нужен только интерес.',
  4: 'Открытый урок бхаратанатьяма в парке: знакомимся с базовыми позами и мудрами. Одежда свободная.',
  5: 'Вечер корейской кухни: готовим простое блюдо вместе и играем в настольные игры. Ингредиенты включены в бюджет.',
  6: 'Выставка уличной графики Токио: прогулка по работам и обсуждение техник. Встречаемся у входа на бульвар.'
};

// Единый обработчик: клик по всей карточке открывает ее мероприятие
document.addEventListener('click', ev => {
  const t = ev.target.closest('[data-open]');
  if (!t) return;
  const inner = ev.target.closest('a, button');
  if (inner && inner !== t) return; // ссылки и кнопки внутри карточки работают сами
  ev.preventDefault();
  openEvent(Number(t.dataset.open));
});

/* Выход: сбрасываем сессию и возвращаем гостевую шапку */
function logout(){
  isAuthed = false; afterAuth = '';
  renderHeader();
  toast('Вы вышли из аккаунта');
  if (location.hash === '' || location.hash === '#index') route(); else location.hash = 'index';
}
$('#logoutBtn').addEventListener('click', logout);

