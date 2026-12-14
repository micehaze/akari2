/* Модальные окна ссылок футера */
const MODALS = {
  about: `<h2>О проекте</h2>
    <p>AKARI — платформа для культурных и фандом-встреч офлайн. Люди находят друг друга по интересам: к-поп, кино, арт, кухня и настолки.</p>
    <ul>
      <li>Организаторы публикуют мероприятия, участники записываются и видят свободные места.</li>
      <li>Безопасные встречи в общественных местах: кафе, выставки, парки.</li>
      <li>Клубы по интересам и регионы: Япония, Южная Корея, Китай, Индия.</li>
    </ul>`,
  rules: `<h2>Правила сообщества</h2>
    <ul>
      <li>Уважайте участников: без травли, дискриминации и давления.</li>
      <li>Приходите вовремя. Отменить запись можно не позднее чем за 24 часа до начала.</li>
      <li>Встречайтесь только в общественных местах. Не зовите участников в личные пространства.</li>
      <li>Адрес открывается за 24 часа до начала, если записалось не меньше 3 участников.</li>
      <li>Создавать свои мероприятия можно после того, как вы посетите не менее 3 мероприятий на платформе. Так мы проверяем организаторов.</li>
      <li>Не публикуйте фото и данные других участников без их согласия.</li>
    </ul>`,
  contacts: `<h2>Контакты</h2>
    <ul>
      <li>Поддержка участников: help@akari-meetups.ru</li>
      <li>Telegram: @akari_support</li>
      <li>Инстаграм: @akari.meetups</li>
      <li>Партнеры и организаторы: partners@akari-meetups.ru</li>
    </ul>
    <p>Мы отвечаем в течение 2 рабочих дней.</p>`
};
function openModal(key){
  $('#modalBody').innerHTML = MODALS[key] || '';
  $('#modal').hidden = false;
  $('#modalClose').focus();
}
function closeModal(){ $('#modal').hidden = true; }
$$('[data-modal]').forEach(a => a.addEventListener('click', ev => { ev.preventDefault(); openModal(a.dataset.modal); }));
$('#modalClose').addEventListener('click', closeModal);
$('#modal').addEventListener('click', ev => { if (ev.target.id === 'modal') closeModal(); });
document.addEventListener('keydown', ev => { if (ev.key === 'Escape' && !$('#modal').hidden) closeModal(); });

$('#newsPrev').addEventListener('click', () => $('#newsTrack').scrollBy({left: -320, behavior: 'smooth'}));
$('#newsNext').addEventListener('click', () => $('#newsTrack').scrollBy({left: 320, behavior: 'smooth'}));

window.addEventListener('hashchange', route);
route();
