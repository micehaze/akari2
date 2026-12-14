/* Подтверждение встречи организатором: убирает чек-ин, ставит «Пройдено», +1 к статусу */
let orgConfirmed = 0; // сколько своих мероприятий организатор подтвердил
function confirmEvent(id){
  const e = EV.find(x => x.id === id);
  if (!e || e.done) return;
  e.done = true;
  orgConfirmed += 1;
  toast('Мероприятие подтверждено: +1 к статусу организатора');
  renderCabinet();
}

