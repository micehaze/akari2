# AKARI: Asian pop-culture community platform

ASP.NET Core MVC, ADO.NET, SQL Server, Razor, custom CSS and JS. "AKARI" is a working title because the PRD leaves the name blank; change it in `appsettings.json` under `Site:Name`.

## Verification status

**This code has not been compiled or run.** The build environment had no .NET SDK, no SQL Server and no internet access. See "What was tested". Expect to fix small compile errors on the first `dotnet build`.

## Design

Figma file: https://www.figma.com/design/9fOwftG2CxjY6kKkLl0pdS (see `design/DESIGN.md`). The site was written before the Figma file existed, so compare the two after your first run.

## Run locally

Requirements: .NET 10 SDK, SQL Server LocalDB (installed with Visual Studio), `sqlcmd`.

```powershell
./run.ps1
```

This runs scripts 01–06, creates the database, loads the demo data and starts the site. Use `./run.ps1 -SkipDb` on later runs. If PowerShell blocks the script, run `powershell -ExecutionPolicy Bypass -File run.ps1`.

Open http://localhost:5080. For a different server, pass `./Database/setup.ps1 -Server "localhost"` and edit `ConnectionStrings:Default` in `src/Meetings/appsettings.json`:

```
Server=localhost;Database=MeetingsDb;Trusted_Connection=True;TrustServerCertificate=True
```

To target .NET 8, change `TargetFramework` in `Meetings.csproj`; the code uses nothing newer. .NET 8 support ends in November 2026.

## Demo accounts

Password for all: `Akari!2026`

| Login | Role |
| --- | --- |
| neon_mika, tape_kenji | Organizer |
| sasha_y2k, lena_lumen, pixel_dan | User |
| admin_akari | Admin (админка) |

## Structure

```
Database/            SQL scripts 01 to 04, setup.ps1
design/              DESIGN.md, tokens.json, static prototype
tools/               gen_assets.py (art + seed), gen_prototype.py, bundle_prototype.py, verify_static.py, check_contrast.py
src/Meetings/
  Controllers/       Thin HTTP layer, one per PRD section, plus PostController
  Data/              DatabaseConnection (SqlConnection, SqlCommand, SqlParameter, SqlDataReader)
  Data/Repositories/ All SQL lives here
  Models/            Entities, category catalogue, view models
  Services/          Passwords, sign-in, image upload
  Views/             Razor
  wwwroot/           tokens.css, components.css, pages.css, lantern.js, calendar.js, validate.js, site.js
```

## Country filter

A bar under the header lets visitors pick Japan, South Korea, China or India. The choice is kept in a cookie and filters the home page, communities, events, calendar and culture journal, and the site search shows every community, upcoming event and article for that country. Database/05_countries.sql adds the Country columns plus China and India content; run it on an existing database too. The connection string now points at (localdb)\\ProjectModels.

## Implemented

Guest browsing of all public pages; registration with role choice; login, logout, cookie auth; community catalog with search and category filter; community pages with gallery, lightbox, events, posts and related communities; event catalog, details, registration and cancellation over jQuery AJAX with a no-JS fallback; monthly calendar from the database with category filters and an upcoming list; culture journal; daily fact with no repeat until the set is exhausted; profile with editing, upcoming events and history; organizer dashboard with full event and post CRUD, cover and photo upload, participant lists.

Security: PBKDF2-SHA256 (600k iterations), parameterized SQL only, antiforgery on every POST, role checks in controllers, ownership checks in both controllers and SQL `WHERE`, login rate limit, local-only return URLs, upload checks by file signature with generated names, SVG uploads refused.

## Deviations from the PRD

- `Meetings.Category` and `Meetings.AdditionalInfo` added: the Create Event form and calendar filters need them, but section 7.4 omits them.
- `DailyFacts.DisplayDate` is nullable; NULL means "not shown yet".
- Member count is the number of distinct users registered for a community's events, since the PRD defines no membership table.
- Organizers may add gallery photos to a community once they have an event in it. The PRD says "with appropriate rights" and gives no owner column.
- `PostController` added so posts have a readable page.
- A cancelled registration is deleted, so history lists past events the user stayed registered for.
- No admin role exists in the PRD, so communities are managed through SQL only.

## What was tested

| Area | How | Result |
| --- | --- | --- |
| CSS, JS, responsive layout, lantern, all 18 screens | Real Chromium via Playwright at 1440, 820 and 390 px on the static prototype, which is a hand-made copy of the views | Pass, no page overflow, no console errors |
| Calendar, lightbox, modals, client validation, mobile menu, reduced motion, keyboard focus in dialogs | 21 automated browser checks on the static prototype | Pass |
| Colour contrast | `tools/check_contrast.py`: WCAG ratios for real token pairs, measured across glossy gradients | Pass, all text pairs at 4.5:1 or better |
| Cross-file consistency | `tools/verify_static.py`: routes, views, partials, model properties, repository methods, schema columns, CSS classes, known Razor errors | Pass; planted defects were caught |
| Seed data | Loaded into SQLite with foreign keys enforced, image paths checked | Pass |
| Seed password hash | Verified with the same PBKDF2 parameters | Pass |
| **C# compile, Razor compile, T-SQL execution, server flows** | **Not run: no toolchain** | **Pending** |

After the first successful run, please walk through: register, login, sign up for and cancel an event, create an event and find it in the calendar, try editing another organizer's event by URL (expect access denied).

## Known limitations

- Fonts load from Google Fonts and fall back to system fonts offline. They were not available during visual QA, so spacing should be rechecked with the real fonts.
- The art is generated. Replace it with real community photos where you have them; organizers can upload through the UI.
- The prototype is a static mirror of the views, so it can drift from them.

## Мобильная версия (iPhone и Android)

Сайт сам подстраивается под телефон, отдельное приложение не нужно.

- Ширина до 760px: нижняя панель вкладок (Главная, Сообщества, Афиша, Календарь, Ещё), меню «Ещё» выезжает снизу.
- Учтены «чёлка» и полоска «Домой» на iPhone (safe-area), поля ввода 16px, поэтому iOS не увеличивает страницу.
- Календарь: нажатие на день показывает встречи этого дня. Таблицы организатора превращаются в карточки.
- Галерея листается свайпом.
- Есть manifest и иконки: сайт можно добавить на главный экран, он откроется без адресной строки.

Открыть с телефона:
1. В Visual Studio выберите профиль запуска «Телефон по Wi-Fi» (список рядом с ▶) и запустите.
2. Разрешите доступ в окне брандмауэра Windows (сеть «Частная»).
3. В командной строке выполните `ipconfig` и найдите IPv4-адрес, например 192.168.1.23.
4. На телефоне в той же Wi-Fi сети откройте `http://192.168.1.23:5080`.
5. По желанию: Safari → «Поделиться» → «На экран Домой»; Chrome → ⋮ → «Добавить на главный экран».

## Публикация в интернет (бесплатно)
Пошаговая инструкция: `DEPLOY_HOSTING.md` (хостинг MonsterASP.NET, .NET 10 + MSSQL, бесплатно, без карты).
Скрипт базы для хостинга: `Database/hosting_all_in_one.sql`.

## Версия 2: Фандом, теги, избранное, личный кабинет, админка

Новое по документу «Структура сайта AKARI»:

| Что | Где | Как устроено |
|---|---|---|
| Кнопки шапки «Фандом», «ЛК», «+», «♥» | `Views/Shared/_Layout.cshtml` | «+» у организатора создаёт мероприятие, у остальных ведёт в Фандом |
| Страница «Фандом» | `FandomController`, `Views/Fandom` | кнопки стран посередине, популярные теги ниже, карточки внизу |
| Теги на фонаре и облако тегов | `Views/Home/Index.cshtml`, `pages.css` | тег на каждой афише столба, облако тегов вокруг фонаря, искры по нажатию на лампу |
| «+» и «♥» на карточках | `Views/Shared/_CardActions.cshtml`, `site.js` | jQuery AJAX, без JS работает обычной отправкой формы |
| Избранное | `FavoritesController`, таблица `Favorites` | ближайшие и прошедшие встречи с ♥ |
| Личный кабинет | `CabinetController`, `cabinet.js` | календарь моих встреч с тегами слева, карточка справа, внизу панель организатора с макетом пустой карточки |
| Страница мероприятия | `Views/Meeting/Details.cshtml` | широкий постер, описание, плашки даты, времени и места справа |
| Смена пароля, код восстановления, удаление и восстановление аккаунта | `AccountController` (Settings, Recover, Restore) | удаление мягкое: 30 дней можно вернуть аккаунт, просто войдя |
| Админка | `AdminController`, `Views/Admin` | сообщества, статьи «Культуры», факты дня, теги, роли пользователей |

База: скрипт `Database/06_fandom_admin.sql` добавляет таблицы `Tags`, `MeetingTags`, `Favorites`,
поля `Users.IsDeleted`, `DeletedAt`, `RecoveryHash`, роль `Admin` и аккаунт `admin_akari` (пароль `Akari!2026`).
Если база уже создана, выполните только этот скрипт. Для хостинга он уже входит в `hosting_all_in_one.sql`.

Восстановить пароль можно тремя способами: ссылкой на почту (версия 3), одноразовым кодом из «Пароль и аккаунт»
или временным паролем от администратора в «Админка → Пользователи».

## Версия 3: билеты, история встреч, модерация, сброс пароля по почте, автотесты

| Что | Где | Как устроено |
|---|---|---|
| «+» и «♥» в списке календаря | `CalendarController.Events`, `calendar.js` | JSON отдаёт отметки пользователя и ссылки, JS рисует те же кнопки, что в Афише; нажатия обрабатывает `site.js` |
| «Добавить в календарь» | `MeetingController.Ics`, `Services/CalendarFile.cs` | файл `.ics` (RFC 5545), время в UTC, напоминания за день и за час |
| Карта места | `Services/MapLinks.cs` | ссылка на поиск адреса в Яндекс Картах на странице встречи, в ЛК и в билете |
| Отзывы и фото после встречи | `MeetingController.AddReview/AddPhoto`, `MemoryRepository` | оставляют записавшиеся и организатор, когда встреча прошла; оценка 1–5, фото до 5 МБ |
| История сообщества | `Views/Community/Details.cshtml` | последние фото и отзывы со всех прошедших встреч сообщества |
| Билет с QR-кодом | `CabinetController.Ticket`, `wwwroot/js/qr.js`, `wwwroot/lib/qrcode` | у каждой записи свой код; в QR ссылка на страницу входа для организатора |
| Отметка «пришёл» | `OrganizerController.CheckIn/ToggleCheckIn` | организатор сканирует QR телефоном или вводит код; отметить можно только гостя своего мероприятия |
| Жалобы | `ReportController`, `Views/Shared/_ReportButton.cshtml` | кнопка «⚑ Пожаловаться» у мероприятия, публикации, отзыва и фото |
| Модерация | `AdminController.Reports/Moderation` | админ скрывает, возвращает или удаляет любое мероприятие и публикацию, разбирает жалобы |
| Сброс пароля по почте | `AccountController.Forgot/Reset`, `Services/EmailSender.cs` | ссылка действует 1 час и один раз, в базе хранится только SHA-256 токена |
| Автотесты | `tests/Meetings.Tests` (xUnit) | около 50 проверок: теги, пароли, коды, токены, файл `.ics`, ссылки на карты, экранирование LIKE, модели |

База: скрипт `Database/07_tickets_reviews_moderation.sql` добавляет `Meetings.IsHidden`, `Posts.IsHidden`,
`Registrations.TicketCode`, `Registrations.CheckedInAt` и таблицы `PasswordResets`, `MeetingReviews`, `MeetingPhotos`, `Reports`
с демо-отзывами и фото. Если база уже создана, выполните только этот скрипт. `setup.ps1` и `hosting_all_in_one.sql` его уже включают.

Скрытое модератором мероприятие пропадает из Афиши, Фандома, календаря, поиска и избранного,
но автор и админ по-прежнему открывают его страницу и видят пометку «скрыто».

### Почта для сброса пароля
Заполните раздел `Smtp` в `appsettings.Production.json` (образец в `appsettings.Production.example.json`).
Для Яндекс Почты нужен пароль приложения: Яндекс ID → Безопасность → Пароли приложений → «Почта».
Пока `Smtp:Host` пустой, письма сохраняются файлами в `App_Data/mail`, а при запуске из Visual Studio
(режим Development) ссылка для сброса показывается прямо на странице «Забыли пароль».

### Автотесты
Visual Studio: **Тест → Обозреватель тестов → Выполнить все**. Командная строка: `dotnet test` в папке с `AKARI.sln`.
Тестам не нужна база: они проверяют логику, которая работает без SQL Server.
