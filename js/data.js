const REG = {'japan':'Япония','south-korea':'Южная Корея','china':'Китай','india':'Индия'};
/* Типы локации, площадки-партнёры и платформы для онлайн-встреч. Новые типы добавляются в LTYPES и PARTNERS. */
const LTYPES = [
  {id:'online', label:'Онлайн'},
  {id:'cafe', label:'Кафе / Кофейня'},
  {id:'exhibition', label:'Выставка'},
  {id:'antikafe', label:'Антикафе / Лофт'}
];
const PLATFORMS = ['Беседа в Telegram', 'Беседа в соцсетях', 'Яндекс Телемост', 'Discord', 'Zoom'];
const PARTNERS = {
  cafe: [
    {id:'c1', name:'Кофейня «Сакура»', addr:'Москва, Тверская, 12', perk:'Скидка 15% для групп Akari', site:'https://example.com/sakura'},
    {id:'c2', name:'Кафе «Токио-Хаус»', addr:'Москва, Арбат, 4', perk:'Бесплатная бронь стола для групп от 3 человек', site:'https://example.com/tokyo-house'},
    {id:'c3', name:'Кофейня «Ханаби»', addr:'Москва, Патриаршие, 2', perk:'Чай в подарок при записи через Akari', site:'https://example.com/hanabi'}
  ],
  exhibition: [
    {id:'x1', name:'Галерея «Стрит-Арт Пространство»', addr:'Москва, Гоголевский бульвар', perk:'Групповой вход со скидкой 20%', site:'https://example.com/street-gallery'},
    {id:'x2', name:'Выставочный зал «Кадр»', addr:'Москва, Покровка, 27', perk:'Бесплатный гид для групп Akari', site:'https://example.com/kadr'}
  ],
  antikafe: [
    {id:'a1', name:'Антикафе «Плюс-Минус»', addr:'Москва, Сретенка, 8', perk:'Первый час бесплатно для участников Akari', site:'https://example.com/plus-minus'},
    {id:'a2', name:'Лофт «Мастерская 9»', addr:'Москва, Большая Почтовая, 9', perk:'Скидка 10% на аренду зала', site:'https://example.com/masterskaya9'}
  ]
};
const PARTNER = Object.fromEntries(Object.values(PARTNERS).flat().map(p => [p.id, p]));
const ltypeOf = e => e.ltype || (e.place === 'Онлайн' ? 'online' : 'cafe');
const mapUrl = e => e.mapUrl || 'https://yandex.ru/maps/?text=' + encodeURIComponent(e.place);
const EV = [
  {id:1,title:'Идем болтать о к-поп и на арт-фестиваль',region:'south-korea',color:'amber',date:'2028-05-19',from:'16:00',to:'18:00',place:'Москва, Тверская, 12', partner:'c1',price:2000,seats:5,taken:2,tags:['к-поп','арт'],org:'Мика'},
  {id:2,title:'Ночь сезонных премьер',region:'japan',color:'pink',date:'2028-05-08',from:'19:00',to:'21:00',place:'Москва, Арбат, 4', partner:'c2',price:0,seats:4,taken:1,tags:['кино'],org:'Ято'},
  {id:3,title:'Пекинская опера для новичков',region:'china',color:'bubblegum',date:'2028-05-24',from:'15:00',to:'17:00',place:'Онлайн', platform:'Discord', link:'https://discord.gg/example-akari',price:0,seats:4,taken:1,tags:['арт'],org:'Лэй'},
  {id:4,title:'Бхаратанатьям: открытый урок',region:'india',color:'lime',date:'2028-05-27',from:'12:00',to:'14:00',place:'Москва, парк Сокольники',price:0,seats:4,taken:3,tags:['арт'],org:'Вы'},
  {id:5,title:'Корейская кухня и настольные игры',region:'south-korea',color:'aqua',date:'2028-06-02',from:'18:00',to:'21:00',place:'Москва, Патриаршие, 2', partner:'c3',price:500,seats:6,taken:2,tags:['кухня','настолки'],org:'Джи'},
  {id:6,title:'Выставка уличной графики Токио',region:'japan',color:'mint',date:'2028-06-10',from:'14:00',to:'16:00',place:'Москва, Гоголевский бульвар', partner:'x1',price:0,seats:5,taken:0,tags:['арт'],org:'Вы'}
];
