let currentId = 1;
const going = new Set([1]);
const saved = new Set();
let region = 'all';
let calY = 2028, calM = 4, calSel = null;
let filt = {from:'', to:'', avail:'all', price:'all', ltype:'all'};
let authMode = 'register';
let isAuthed = false;
let afterAuth = '';
const ORGANIZER_MIN = 3; // сколько мероприятий нужно посетить, чтобы создавать свои
let attended = 0;
let previewId = null; // событие, которое показано в превью личного кабинета
let feedFocus = null; // с какого события начинается лента
const canCreate = () => isAuthed && attended >= ORGANIZER_MIN;
let isAdmin = false; // демо-переключатель админ-панели
const attendSet = new Set(); // ключи присутствия: "eventId|участник" или "eventId|me"
let venuePick = null; // выбранная площадка-партнёр в форме
let platformPick = null; // выбранная платформа для онлайн-встречи
let editId = null; // редактируемое мероприятие (null - новое)

