-- 04. Демонстрационные данные. СГЕНЕРИРОВАНО tools/gen_assets.py, править там.
-- Даты мероприятий считаются от текущего дня, поэтому календарь всегда заполнен.
-- Пароль всех демо-аккаунтов: Akari!2026
USE MeetingsDb;
GO
SET QUOTED_IDENTIFIER ON;
SET NOCOUNT ON;
GO
IF EXISTS (SELECT 1 FROM dbo.Users)
BEGIN
    PRINT N'Данные уже есть, пропускаю.';
    SET NOEXEC ON;
END
GO
SET IDENTITY_INSERT dbo.Users ON;
INSERT INTO dbo.Users (Id, Username, Email, PasswordHash, Role, AvatarUrl, Bio, CreatedAt) VALUES (1, N'neon_mika', N'mika@akari.demo', N'pbkdf2-sha256$600000$aPuqBNUHbg54jJAEABnVmA==$K79kIuyV8qbtObj3i7eE0S0NW6uQd8f7UXDZVBvI2w8=', N'Organizer', N'/images/avatars/u1.svg', N'Организую встречи по манге и K-pop. Если что-то горит, значит, это фонарь.', DATEADD(day, -180, GETDATE()));
INSERT INTO dbo.Users (Id, Username, Email, PasswordHash, Role, AvatarUrl, Bio, CreatedAt) VALUES (2, N'tape_kenji', N'kenji@akari.demo', N'pbkdf2-sha256$600000$aPuqBNUHbg54jJAEABnVmA==$K79kIuyV8qbtObj3i7eE0S0NW6uQd8f7UXDZVBvI2w8=', N'Organizer', N'/images/avatars/u2.svg', N'Собираю кассеты, кино и людей, которые их любят.', DATEADD(day, -160, GETDATE()));
INSERT INTO dbo.Users (Id, Username, Email, PasswordHash, Role, AvatarUrl, Bio, CreatedAt) VALUES (3, N'sasha_y2k', N'sasha@akari.demo', N'pbkdf2-sha256$600000$aPuqBNUHbg54jJAEABnVmA==$K79kIuyV8qbtObj3i7eE0S0NW6uQd8f7UXDZVBvI2w8=', N'User', N'/images/avatars/u3.svg', N'Смотрю аниме, учу хангыль, теряю контроллеры.', DATEADD(day, -140, GETDATE()));
INSERT INTO dbo.Users (Id, Username, Email, PasswordHash, Role, AvatarUrl, Bio, CreatedAt) VALUES (4, N'lena_lumen', N'lena@akari.demo', N'pbkdf2-sha256$600000$aPuqBNUHbg54jJAEABnVmA==$K79kIuyV8qbtObj3i7eE0S0NW6uQd8f7UXDZVBvI2w8=', N'User', N'/images/avatars/u4.svg', N'Косплей и каллиграфия.', DATEADD(day, -120, GETDATE()));
INSERT INTO dbo.Users (Id, Username, Email, PasswordHash, Role, AvatarUrl, Bio, CreatedAt) VALUES (5, N'pixel_dan', N'dan@akari.demo', N'pbkdf2-sha256$600000$aPuqBNUHbg54jJAEABnVmA==$K79kIuyV8qbtObj3i7eE0S0NW6uQd8f7UXDZVBvI2w8=', N'User', N'/images/avatars/u5.svg', N'Играю в файтинги плохо, но с душой.', DATEADD(day, -100, GETDATE()));
SET IDENTITY_INSERT dbo.Users OFF;
GO
SET IDENTITY_INSERT dbo.Communities ON;
INSERT INTO dbo.Communities (Id, Name, Category, ShortDescription, Description, CoverImageUrl, CreatedAt) VALUES (1, N'Манга-бункер', N'Anime & Manga', N'Подвальный клуб читателей манги и зрителей сезонных тайтлов.', N'Манга-бункер собирается там, где обычно хранят старые журналы. Раз в две недели мы обсуждаем один том и один сезонный тайтл, меняемся книгами и спорим о концовках. Новичкам выдаём список на вечер и не экзаменуем.

Формат простой: час разговора, час свободного чтения, чай за счёт клуба.', N'/images/covers/c1.svg', DATEADD(day, -290, GETDATE()));
INSERT INTO dbo.Communities (Id, Name, Category, ShortDescription, Description, CoverImageUrl, CreatedAt) VALUES (2, N'Сигнал Сеула', N'K-pop', N'Танцевальные сборы и разборы хореографии K-pop по выходным.', N'Сигнал Сеула — открытая танцевальная группа. Мы разбираем хореографию по счётам, делим зал по уровням и снимаем финальный проход на одну камеру. Зеркала есть, опыт не обязателен.

В конце месяца проводим случайный танцевальный круг, куда приходят все, кто выучил хотя бы один припев.', N'/images/covers/c2.svg', DATEADD(day, -280, GETDATE()));
INSERT INTO dbo.Communities (Id, Name, Category, ShortDescription, Description, CoverImageUrl, CreatedAt) VALUES (3, N'Клуб кассет Токио', N'J-pop', N'Слушаем сити-поп и J-pop с кассет, винила и плохих колонок.', N'Клуб кассет Токио начался с коробки плёнок, купленной наугад. Теперь на встречах мы слушаем альбом целиком, а потом обмениваемся находками. Участники приносят свои записи и плейлисты.

Главное правило: альбом не перематываем, даже если на второй стороне баллада.', N'/images/covers/c3.svg', DATEADD(day, -270, GETDATE()));
INSERT INTO dbo.Communities (Id, Name, Category, ShortDescription, Description, CoverImageUrl, CreatedAt) VALUES (4, N'Комната ханок', N'Korean Culture', N'Корейский язык, кухня и настольные игры за одним столом.', N'Комната ханок — разговорный клуб для тех, кто учит корейский или просто любит корейскую культуру. На встречах мы готовим простые блюда, играем в ют-нори и разбираем фразы из дорам.

Уровень языка не важен: за столом всегда найдётся тот, кто переведёт.', N'/images/covers/c4.svg', DATEADD(day, -260, GETDATE()));
INSERT INTO dbo.Communities (Id, Name, Category, ShortDescription, Description, CoverImageUrl, CreatedAt) VALUES (5, N'Энгава', N'Japanese Culture', N'Тихие встречи о японских ремёслах, каллиграфии и чайной культуре.', N'Энгава — это веранда японского дома, место между садом и комнатой. Так и наши встречи: без спешки, с тушью, бумагой и чаем. Мы пробуем каллиграфию, фуросики и кинцуги под руководством участников, которые этим занимаются.

Материалы выдаём на месте.', N'/images/covers/c5.svg', DATEADD(day, -250, GETDATE()));
INSERT INTO dbo.Communities (Id, Name, Category, ShortDescription, Description, CoverImageUrl, CreatedAt) VALUES (6, N'Цех косплея', N'Cosplay', N'Мастерская костюмов: выкройки, парики, крафт и фотосеты.', N'Цех косплея — рабочая мастерская. Приходите с незаконченным костюмом, и вам помогут с выкройкой, париком или бронёй из термопластика. Раз в месяц устраиваем общий фотосет.

Швейные машины и фен есть, клей приносите свой, он всегда заканчивается.', N'/images/covers/c6.svg', DATEADD(day, -240, GETDATE()));
INSERT INTO dbo.Communities (Id, Name, Category, ShortDescription, Description, CoverImageUrl, CreatedAt) VALUES (7, N'Вставь монету', N'Gaming', N'Файтинги, ритм-игры и японские RPG в локальной сети.', N'Вставь монету — игровые вечера за одним экраном. Мы проводим турниры по файтингам, играем в ритм-игры и проходим японские RPG по очереди. Контроллеры общие, очередь честная.

Победитель вечера выбирает игру на следующий раз.', N'/images/covers/c7.svg', DATEADD(day, -230, GETDATE()));
INSERT INTO dbo.Communities (Id, Name, Category, ShortDescription, Description, CoverImageUrl, CreatedAt) VALUES (8, N'Неоновый кинозал', N'Asian Cinema', N'Ночные показы азиатского кино с обсуждением после титров.', N'Неоновый кинозал показывает гонконгские боевики, корейские триллеры и японскую анимацию восьмидесятых. После титров остаёмся обсудить, что это было.

Программу сезона выбирают участники голосованием.', N'/images/covers/c8.svg', DATEADD(day, -220, GETDATE()));
INSERT INTO dbo.Communities (Id, Name, Category, ShortDescription, Description, CoverImageUrl, CreatedAt) VALUES (9, N'Архив Харадзюку', N'Asian Fashion', N'Уличная мода Азии: своп, стилизация и разбор журналов.', N'Архив Харадзюку изучает уличную моду по старым журналам и новым находкам. Мы устраиваем свопы, разбираем образы и пробуем собрать свой из того, что есть в шкафу.

Главный экспонат архива — стопка журналов начала двухтысячных.', N'/images/covers/c9.svg', DATEADD(day, -210, GETDATE()));
SET IDENTITY_INSERT dbo.Communities OFF;
GO
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (1, N'/images/gallery/c1_1.svg', N'Встреча в полном составе');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (1, N'/images/gallery/c1_2.svg', N'За работой');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (1, N'/images/gallery/c1_3.svg', N'Перерыв и разговоры');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (1, N'/images/gallery/c1_4.svg', N'Финальный кадр вечера');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (1, N'/images/gallery/c1_5.svg', N'Новички клуба');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (1, N'/images/gallery/c1_6.svg', N'Детали крупным планом');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (2, N'/images/gallery/c2_1.svg', N'Встреча в полном составе');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (2, N'/images/gallery/c2_2.svg', N'За работой');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (2, N'/images/gallery/c2_3.svg', N'Перерыв и разговоры');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (2, N'/images/gallery/c2_4.svg', N'Финальный кадр вечера');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (2, N'/images/gallery/c2_5.svg', N'Новички клуба');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (2, N'/images/gallery/c2_6.svg', N'Детали крупным планом');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (3, N'/images/gallery/c3_1.svg', N'Встреча в полном составе');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (3, N'/images/gallery/c3_2.svg', N'За работой');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (3, N'/images/gallery/c3_3.svg', N'Перерыв и разговоры');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (3, N'/images/gallery/c3_4.svg', N'Финальный кадр вечера');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (3, N'/images/gallery/c3_5.svg', N'Новички клуба');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (3, N'/images/gallery/c3_6.svg', N'Детали крупным планом');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (4, N'/images/gallery/c4_1.svg', N'Встреча в полном составе');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (4, N'/images/gallery/c4_2.svg', N'За работой');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (4, N'/images/gallery/c4_3.svg', N'Перерыв и разговоры');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (4, N'/images/gallery/c4_4.svg', N'Финальный кадр вечера');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (4, N'/images/gallery/c4_5.svg', N'Новички клуба');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (4, N'/images/gallery/c4_6.svg', N'Детали крупным планом');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (5, N'/images/gallery/c5_1.svg', N'Встреча в полном составе');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (5, N'/images/gallery/c5_2.svg', N'За работой');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (5, N'/images/gallery/c5_3.svg', N'Перерыв и разговоры');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (5, N'/images/gallery/c5_4.svg', N'Финальный кадр вечера');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (5, N'/images/gallery/c5_5.svg', N'Новички клуба');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (5, N'/images/gallery/c5_6.svg', N'Детали крупным планом');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (6, N'/images/gallery/c6_1.svg', N'Встреча в полном составе');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (6, N'/images/gallery/c6_2.svg', N'За работой');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (6, N'/images/gallery/c6_3.svg', N'Перерыв и разговоры');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (6, N'/images/gallery/c6_4.svg', N'Финальный кадр вечера');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (6, N'/images/gallery/c6_5.svg', N'Новички клуба');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (6, N'/images/gallery/c6_6.svg', N'Детали крупным планом');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (7, N'/images/gallery/c7_1.svg', N'Встреча в полном составе');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (7, N'/images/gallery/c7_2.svg', N'За работой');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (7, N'/images/gallery/c7_3.svg', N'Перерыв и разговоры');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (7, N'/images/gallery/c7_4.svg', N'Финальный кадр вечера');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (7, N'/images/gallery/c7_5.svg', N'Новички клуба');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (7, N'/images/gallery/c7_6.svg', N'Детали крупным планом');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (8, N'/images/gallery/c8_1.svg', N'Встреча в полном составе');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (8, N'/images/gallery/c8_2.svg', N'За работой');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (8, N'/images/gallery/c8_3.svg', N'Перерыв и разговоры');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (8, N'/images/gallery/c8_4.svg', N'Финальный кадр вечера');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (8, N'/images/gallery/c8_5.svg', N'Новички клуба');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (8, N'/images/gallery/c8_6.svg', N'Детали крупным планом');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (9, N'/images/gallery/c9_1.svg', N'Встреча в полном составе');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (9, N'/images/gallery/c9_2.svg', N'За работой');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (9, N'/images/gallery/c9_3.svg', N'Перерыв и разговоры');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (9, N'/images/gallery/c9_4.svg', N'Финальный кадр вечера');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (9, N'/images/gallery/c9_5.svg', N'Новички клуба');
INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES (9, N'/images/gallery/c9_6.svg', N'Детали крупным планом');
GO
SET IDENTITY_INSERT dbo.Meetings ON;
INSERT INTO dbo.Meetings (Id, Title, Description, Category, EventDate, Location, CoverImageUrl, AdditionalInfo, CommunityId, OrganizerId) VALUES (1, N'Ночь сезонных премьер', N'Смотрим первые серии сезона подряд и голосуем, что оставить в списке.', N'Anime & Manga', DATEADD(hour, 19, CAST(CAST(DATEADD(day, 3, GETDATE()) AS DATE) AS DATETIME)), N'Москва, лофт «Подвал №4»', N'/images/events/e1.svg', N'Приносите подушку, стульев на всех не хватает.', 1, 1);
INSERT INTO dbo.Meetings (Id, Title, Description, Category, EventDate, Location, CoverImageUrl, AdditionalInfo, CommunityId, OrganizerId) VALUES (2, N'Random Dance: открытый круг', N'Звучит случайный припев, в круг выходит тот, кто его знает. Подходит для любого уровня.', N'K-pop', DATEADD(hour, 17, CAST(CAST(DATEADD(day, 5, GETDATE()) AS DATE) AS DATETIME)), N'Москва, танцзал «Зеркало»', N'/images/events/e2.svg', N'Сменная обувь обязательна.', 2, 1);
INSERT INTO dbo.Meetings (Id, Title, Description, Category, EventDate, Location, CoverImageUrl, AdditionalInfo, CommunityId, OrganizerId) VALUES (3, N'Сити-поп: сторона А и сторона Б', N'Слушаем три альбома целиком на кассетах и обмениваемся записями.', N'J-pop', DATEADD(hour, 20, CAST(CAST(DATEADD(day, 8, GETDATE()) AS DATE) AS DATETIME)), N'Москва, бар «Кассета»', N'/images/events/e3.svg', NULL, 3, 2);
INSERT INTO dbo.Meetings (Id, Title, Description, Category, EventDate, Location, CoverImageUrl, AdditionalInfo, CommunityId, OrganizerId) VALUES (4, N'Кимчи и ют-нори', N'Готовим кимчи по семейному рецепту и играем в ют-нори.', N'Korean Culture', DATEADD(hour, 18, CAST(CAST(DATEADD(day, 10, GETDATE()) AS DATE) AS DATETIME)), N'Москва, кухня-студия «Сковородка»', N'/images/events/e4.svg', N'Фартуки выдаём. Сообщите об аллергии организатору.', 4, 2);
INSERT INTO dbo.Meetings (Id, Title, Description, Category, EventDate, Location, CoverImageUrl, AdditionalInfo, CommunityId, OrganizerId) VALUES (5, N'Вечер каллиграфии сёдо', N'Пробуем базовые штрихи и пишем свой первый иероглиф.', N'Japanese Culture', DATEADD(hour, 18, CAST(CAST(DATEADD(day, 12, GETDATE()) AS DATE) AS DATETIME)), N'Москва, студия «Белый лист»', N'/images/events/e5.svg', N'Тушь и бумага включены.', 5, 1);
INSERT INTO dbo.Meetings (Id, Title, Description, Category, EventDate, Location, CoverImageUrl, AdditionalInfo, CommunityId, OrganizerId) VALUES (6, N'Парикмахерская для париков', N'Практикум по укладке и ремонту косплей-париков.', N'Cosplay', DATEADD(hour, 14, CAST(CAST(DATEADD(day, 15, GETDATE()) AS DATE) AS DATETIME)), N'Москва, мастерская «Цех»', N'/images/events/e6.svg', N'Приносите свой парик и фиксатор.', 6, 2);
INSERT INTO dbo.Meetings (Id, Title, Description, Category, EventDate, Location, CoverImageUrl, AdditionalInfo, CommunityId, OrganizerId) VALUES (7, N'Турнир по файтингам', N'Двойное выбывание на одном экране с живыми комментаторами.', N'Gaming', DATEADD(hour, 16, CAST(CAST(DATEADD(day, 17, GETDATE()) AS DATE) AS DATETIME)), N'Москва, клуб «1P»', N'/images/events/e7.svg', N'Регистрация на месте закрывается за 15 минут до старта.', 7, 1);
INSERT INTO dbo.Meetings (Id, Title, Description, Category, EventDate, Location, CoverImageUrl, AdditionalInfo, CommunityId, OrganizerId) VALUES (8, N'Гонконг после полуночи', N'Двойной сеанс гонконгского боевика с обсуждением в перерыве.', N'Asian Cinema', DATEADD(hour, 22, CAST(CAST(DATEADD(day, 20, GETDATE()) AS DATE) AS DATETIME)), N'Москва, кинозал «Неон»', N'/images/events/e8.svg', NULL, 8, 2);
INSERT INTO dbo.Meetings (Id, Title, Description, Category, EventDate, Location, CoverImageUrl, AdditionalInfo, CommunityId, OrganizerId) VALUES (9, N'Своп уличной моды', N'Меняемся вещами и разбираем образы из журналов начала 2000-х.', N'Asian Fashion', DATEADD(hour, 15, CAST(CAST(DATEADD(day, 23, GETDATE()) AS DATE) AS DATETIME)), N'Москва, галерея «Архив»', N'/images/events/e9.svg', N'Принесите от одной до пяти вещей в хорошем состоянии.', 9, 1);
INSERT INTO dbo.Meetings (Id, Title, Description, Category, EventDate, Location, CoverImageUrl, AdditionalInfo, CommunityId, OrganizerId) VALUES (10, N'Манга-обмен: том за том', N'Приносите прочитанный том и забирайте другой.', N'Anime & Manga', DATEADD(hour, 16, CAST(CAST(DATEADD(day, 26, GETDATE()) AS DATE) AS DATETIME)), N'Москва, лофт «Подвал №4»', N'/images/events/e10.svg', NULL, 1, 1);
INSERT INTO dbo.Meetings (Id, Title, Description, Category, EventDate, Location, CoverImageUrl, AdditionalInfo, CommunityId, OrganizerId) VALUES (11, N'Хореолаборатория', N'Разбираем одну связку на три уровня сложности.', N'K-pop', DATEADD(hour, 18, CAST(CAST(DATEADD(day, 29, GETDATE()) AS DATE) AS DATETIME)), N'Москва, танцзал «Зеркало»', N'/images/events/e11.svg', NULL, 2, 1);
INSERT INTO dbo.Meetings (Id, Title, Description, Category, EventDate, Location, CoverImageUrl, AdditionalInfo, CommunityId, OrganizerId) VALUES (12, N'Фестиваль фонарей АКАРИ', N'Большой сбор всех сообществ: фонари, еда, сцена и маркет фанатских товаров.', N'Japanese Culture', DATEADD(hour, 17, CAST(CAST(DATEADD(day, 34, GETDATE()) AS DATE) AS DATETIME)), N'Москва, парк «Красная Пресня»', N'/images/events/e12.svg', N'Вход свободный, запись нужна для подсчёта гостей.', 5, 2);
INSERT INTO dbo.Meetings (Id, Title, Description, Category, EventDate, Location, CoverImageUrl, AdditionalInfo, CommunityId, OrganizerId) VALUES (13, N'Фотосет в неоновом переходе', N'Общий косплей-фотосет с цветным светом.', N'Cosplay', DATEADD(hour, 19, CAST(CAST(DATEADD(day, 38, GETDATE()) AS DATE) AS DATETIME)), N'Москва, студия «Переход»', N'/images/events/e13.svg', NULL, 6, 2);
INSERT INTO dbo.Meetings (Id, Title, Description, Category, EventDate, Location, CoverImageUrl, AdditionalInfo, CommunityId, OrganizerId) VALUES (14, N'Ретро-вечер ритм-игр', N'Ритм-игры на старых контроллерах и турнир на точность.', N'Gaming', DATEADD(hour, 18, CAST(CAST(DATEADD(day, 44, GETDATE()) AS DATE) AS DATETIME)), N'Москва, клуб «1P»', N'/images/events/e14.svg', NULL, 7, 1);
INSERT INTO dbo.Meetings (Id, Title, Description, Category, EventDate, Location, CoverImageUrl, AdditionalInfo, CommunityId, OrganizerId) VALUES (15, N'Манга-бункер: прошлый сезон', N'Итоги прошлого сезона.', N'Anime & Manga', DATEADD(hour, 19, CAST(CAST(DATEADD(day, -14, GETDATE()) AS DATE) AS DATETIME)), N'Москва, лофт «Подвал №4»', N'/images/events/e15.svg', NULL, 1, 1);
INSERT INTO dbo.Meetings (Id, Title, Description, Category, EventDate, Location, CoverImageUrl, AdditionalInfo, CommunityId, OrganizerId) VALUES (16, N'Кассетный своп', N'Обмен кассетами и записями.', N'J-pop', DATEADD(hour, 18, CAST(CAST(DATEADD(day, -21, GETDATE()) AS DATE) AS DATETIME)), N'Москва, бар «Кассета»', N'/images/events/e16.svg', NULL, 3, 2);
SET IDENTITY_INSERT dbo.Meetings OFF;
GO
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (1, 2);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (1, 3);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (1, 4);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (1, 5);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (1, 6);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (1, 8);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (1, 12);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (1, 13);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (1, 15);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (1, 16);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (2, 1);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (2, 2);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (2, 3);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (2, 4);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (2, 5);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (2, 7);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (2, 8);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (2, 9);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (2, 11);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (2, 12);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (2, 14);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (2, 16);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (3, 1);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (3, 2);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (3, 4);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (3, 5);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (3, 6);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (3, 7);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (3, 8);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (3, 10);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (3, 11);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (3, 12);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (3, 13);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (3, 14);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (3, 15);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (3, 16);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (4, 1);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (4, 2);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (4, 3);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (4, 4);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (4, 7);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (4, 8);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (4, 9);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (4, 10);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (4, 11);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (4, 12);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (4, 15);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (4, 16);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (5, 1);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (5, 2);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (5, 3);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (5, 4);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (5, 7);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (5, 8);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (5, 10);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (5, 11);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (5, 12);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (5, 13);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (5, 14);
INSERT INTO dbo.Registrations (UserId, MeetingId) VALUES (5, 16);
GO
INSERT INTO dbo.Posts (Title, Content, ImageUrl, CommunityId, AuthorId, CreatedAt) VALUES (N'Что смотрим на Ночи премьер', N'Составили список из шести первых серий. Голосование откроем прямо в зале, а итоговый список опубликуем здесь же на следующий день.

Если хотите добавить тайтл, напишите нам до пятницы.', N'/images/gallery/c1_1.svg', 1, 1, DATEADD(day, -1, GETDATE()));
INSERT INTO dbo.Posts (Title, Content, ImageUrl, CommunityId, AuthorId, CreatedAt) VALUES (N'Новые зеркала в зале', N'Танцзал заменил зеркала вдоль всей стены, и теперь видно всю линию. На этой неделе проведём пробный прогон, чтобы проверить, как встанут три уровня.', N'/images/gallery/c2_1.svg', 2, 1, DATEADD(day, -3, GETDATE()));
INSERT INTO dbo.Posts (Title, Content, ImageUrl, CommunityId, AuthorId, CreatedAt) VALUES (N'Нашли коробку кассет 1986 года', N'В коробке оказалось сорок плёнок, половина подписана от руки. Послушаем лучшие на следующей встрече. Если узнаете запись, расскажите нам, откуда она.', N'/images/gallery/c3_1.svg', 3, 2, DATEADD(day, -5, GETDATE()));
INSERT INTO dbo.Posts (Title, Content, ImageUrl, CommunityId, AuthorId, CreatedAt) VALUES (N'Рецепт кимчи от участницы клуба', N'Нари поделилась семейным рецептом: меньше сахара, больше груши. Попробуем его на встрече, а карточку с рецептом выдадим всем участникам.', N'/images/gallery/c4_1.svg', 4, 2, DATEADD(day, -6, GETDATE()));
INSERT INTO dbo.Posts (Title, Content, ImageUrl, CommunityId, AuthorId, CreatedAt) VALUES (N'Как ухаживать за кистью', N'После занятия кисть нужно промыть холодной водой и сушить ворсом вниз. Простое правило продлевает ей жизнь на годы.', N'/images/gallery/c5_1.svg', 5, 1, DATEADD(day, -8, GETDATE()));
INSERT INTO dbo.Posts (Title, Content, ImageUrl, CommunityId, AuthorId, CreatedAt) VALUES (N'Итоги последнего фотосета', N'Сняли двенадцать образов за четыре часа. Лучшие кадры добавили в галерею сообщества, остальные отправим участникам лично.', N'/images/gallery/c6_1.svg', 6, 2, DATEADD(day, -9, GETDATE()));
INSERT INTO dbo.Posts (Title, Content, ImageUrl, CommunityId, AuthorId, CreatedAt) VALUES (N'Таблица турнира готова', N'Сетка на шестнадцать игроков опубликована. Если вы записались и не сможете прийти, отмените запись, чтобы место получил следующий участник.', N'/images/gallery/c7_1.svg', 7, 1, DATEADD(day, -2, GETDATE()));
INSERT INTO dbo.Posts (Title, Content, ImageUrl, CommunityId, AuthorId, CreatedAt) VALUES (N'Голосуем за программу сезона', N'В списке восемь фильмов, показать сможем четыре. Голосование идёт до конца недели.', N'/images/gallery/c8_1.svg', 8, 2, DATEADD(day, -4, GETDATE()));
GO
INSERT INTO dbo.CultureArticles (Title, Category, Content, CoverImageUrl) VALUES (N'Почему фонари стоят у дорог храмов', N'Japanese Culture', N'Торо, каменные и бронзовые фонари, пришли в Японию вместе с буддизмом.

## Свет как подношение
Сначала фонари стояли только у храмов, и зажечь их считалось благим делом. Жертвователи вырезали на камне свои имена.

![Аллея фонарей](/images/culture/inline-1.svg)

## Из храма в сад
В эпоху чайной церемонии мастера перенесли фонарь в сад. Он освещал путь гостя к чайному домику и задавал ритм прогулки.

## Сегодня
Фонари по-прежнему зажигают на праздниках, а тысячи бумажных огней отпускают по воде в память об ушедших.', N'/images/culture/a1.svg');
INSERT INTO dbo.CultureArticles (Title, Category, Content, CoverImageUrl) VALUES (N'Ханбок: как читать цвета', N'Korean Culture', N'Традиционный корейский костюм связан с пятью цветами, каждый из которых соотносится со стороной света.

## Пять направлений
Синий означает восток, красный юг, белый запад, чёрный север, а жёлтый центр.

## Современный ханбок
Сегодня дизайнеры укорачивают юбки и добавляют карманы. Традиция живёт и в повседневной одежде.', N'/images/culture/a2.svg');
INSERT INTO dbo.CultureArticles (Title, Category, Content, CoverImageUrl) VALUES (N'Лунный новый год за пределами Китая', N'Chinese Culture', N'Праздник отмечают по всей Восточной и Юго-Восточной Азии, и в каждой стране у него свой характер.

## Красные конверты
Детям и младшим родственникам дарят деньги в красных конвертах, чтобы передать удачу.

## Шум и свет
Петарды и фонари отгоняют злых духов и открывают новый год.', N'/images/culture/a3.svg');
INSERT INTO dbo.CultureArticles (Title, Category, Content, CoverImageUrl) VALUES (N'Как устроена подготовка айдолов', N'Asian Pop Music', N'Система подготовки исполнителей в Корее и Японии устроена как долгая школа.

## Годы до дебюта
Стажёры годами учат вокал, танец и языки, прежде чем попасть в группу.

## Фандом как соавтор
Фанаты организуют голосования, закупают альбомы и влияют на чарты.', N'/images/culture/a4.svg');
INSERT INTO dbo.CultureArticles (Title, Category, Content, CoverImageUrl) VALUES (N'Звуки и полутона манги', N'Anime & Manga', N'Манга передаёт звук и движение графическими средствами.

## Звукоподражания
Японский язык богат словами, изображающими даже тишину. Художники рисуют их как часть кадра.

## Скринтон
Точечная плёнка дала манге узнаваемые полутона задолго до цифровых планшетов.', N'/images/culture/a5.svg');
INSERT INTO dbo.CultureArticles (Title, Category, Content, CoverImageUrl) VALUES (N'Гонконгский экшен и его хореографы', N'Asian Cinema', N'Постановщики боёв из Гонконга изменили боевики во всём мире.

## Школа оперы
Многие актёры прошли пекинскую оперу и принесли на экран её акробатику.

## Съёмка длинным планом
Камера показывает движение целиком, поэтому трюк нельзя спрятать монтажом.', N'/images/culture/a6.svg');
INSERT INTO dbo.CultureArticles (Title, Category, Content, CoverImageUrl) VALUES (N'Обон: праздник возвращения предков', N'Traditional Festivals', N'Летом семьи в Японии приглашают души предков домой.

## Танец бон
Жители собираются вокруг помоста и танцуют один круг на всех.

## Огни на воде
В конце праздника фонари отпускают по реке, провожая гостей обратно.', N'/images/culture/a7.svg');
INSERT INTO dbo.CultureArticles (Title, Category, Content, CoverImageUrl) VALUES (N'Харадзюку и журналы уличной моды', N'Fashion & Street Culture', N'Район Токио стал лабораторией уличного стиля, а журналы её архивом.

## Улица вместо подиума
Фотографы снимали прохожих, и образ подростка попадал на обложку.

## Пешеходные воскресенья
Пока улицу закрывали для машин, она работала как сцена.', N'/images/culture/a8.svg');
INSERT INTO dbo.CultureArticles (Title, Category, Content, CoverImageUrl) VALUES (N'Рамэн: блюдо, которое путешествует', N'Food & Cuisine', N'Рамэн пришёл в Японию из Китая и превратился в сотни региональных стилей.

## Четыре основы
Бульон обычно делят на соевый, солевой, мисо и тонкоцу.

## Лапша по погоде
Мастера меняют тесто в зависимости от влажности воздуха.', N'/images/culture/a9.svg');
INSERT INTO dbo.CultureArticles (Title, Category, Content, CoverImageUrl) VALUES (N'Хангыль: алфавит с автором', N'Language & Traditions', N'Корейский алфавит был создан намеренно и обнародован в XV веке.

## Форма звука
Согласные буквы показывают положение языка и губ.

## День хангыля
В Южной Корее созданию письма посвящён государственный праздник.', N'/images/culture/a10.svg');
GO
INSERT INTO dbo.DailyFacts (Title, Content, Category) VALUES (N'Манга читается справа налево', N'Традиционное японское письмо шло сверху вниз и справа налево, поэтому страницы манги и сегодня листают в обратную для европейца сторону.', N'Anime & Manga');
INSERT INTO dbo.DailyFacts (Title, Content, Category) VALUES (N'Хангыль создан по указу', N'Корейский алфавит разработан при короле Седжоне и обнародован в 1446 году. Форма букв связана с положением органов речи.', N'Language & Traditions');
INSERT INTO dbo.DailyFacts (Title, Content, Category) VALUES (N'Кинцуги подчёркивает трещину', N'Японские мастера склеивают разбитую посуду лаком с золотой пылью. Трещина становится частью истории предмета.', N'Japanese Culture');
INSERT INTO dbo.DailyFacts (Title, Content, Category) VALUES (N'Рамэн родом из Китая', N'Лапша в бульоне попала в Японию с китайскими поварами и лишь в XX веке стала национальным блюдом.', N'Food & Cuisine');
INSERT INTO dbo.DailyFacts (Title, Content, Category) VALUES (N'На концертах K-pop светятся палочки', N'Многие группы выпускают свои лайтстики, а их цветом на концерте может управлять центральная система по радиосигналу.', N'Asian Pop Music');
INSERT INTO dbo.DailyFacts (Title, Content, Category) VALUES (N'Караоке значит «пустой оркестр»', N'Кара значит «пустой», а оке — сокращение от «оркестр». Машины для пения появились в Японии в начале 1970-х.', N'Asian Pop Music');
INSERT INTO dbo.DailyFacts (Title, Content, Category) VALUES (N'Game Boy вышел в апреле 1989 года', N'Портативная консоль поступила в продажу в Японии весной 1989 года и стала одной из самых популярных в истории.', N'Gaming');
INSERT INTO dbo.DailyFacts (Title, Content, Category) VALUES (N'Слово «косплей» родилось в Японии', N'Слово сложилось из английских costume и play. Его популяризировал журналист Нобуюки Такахаси в 1980-е.', N'Cosplay');
INSERT INTO dbo.DailyFacts (Title, Content, Category) VALUES (N'Торо пришли с буддизмом', N'Каменные фонари появились в Японии вместе с буддизмом и сначала служили подношением света в храмах.', N'Traditional Festivals');
INSERT INTO dbo.DailyFacts (Title, Content, Category) VALUES (N'Чимчильбан открыт круглосуточно', N'Корейские банные комплексы служат местом отдыха: там можно поспать, поесть и посмотреть телевизор.', N'Korean Culture');
INSERT INTO dbo.DailyFacts (Title, Content, Category) VALUES (N'Иероглиф 灯 значит «светильник»', N'От этого знака происходит одно из написаний слова акари, давшего имя нашей платформе.', N'Language & Traditions');
INSERT INTO dbo.DailyFacts (Title, Content, Category) VALUES (N'Цветение сакуры отслеживают как фронт', N'Японские метеослужбы публикуют прогноз цветения, а линию сакура-дзэнсэн показывают на карте от юга к северу.', N'Japanese Culture');
INSERT INTO dbo.DailyFacts (Title, Content, Category) VALUES (N'Чогори завязывается лентой', N'Традиционная кофта ханбока застёгивается не пуговицами, а завязкой-корым, и умение её завязать передают от старших к младшим.', N'Fashion & Street Culture');
INSERT INTO dbo.DailyFacts (Title, Content, Category) VALUES (N'Гонконг снимал сотни фильмов в год', N'На пике в начале 1990-х кинематограф Гонконга был одним из самых продуктивных в мире при населении менее шести миллионов.', N'Asian Cinema');
GO
SET NOEXEC OFF;
GO
