-- 05. Страны: фильтр по Японии, Корее, Китаю и Индии во всех разделах.
-- Запускать после 01–04. Скрипт можно запускать повторно: уже сделанное он пропускает.
USE MeetingsDb;
GO
SET QUOTED_IDENTIFIER ON;
SET NOCOUNT ON;
GO
IF COL_LENGTH(N'dbo.Communities', N'Country') IS NULL
    ALTER TABLE dbo.Communities ADD Country NVARCHAR(20) NULL;
IF COL_LENGTH(N'dbo.CultureArticles', N'Country') IS NULL
    ALTER TABLE dbo.CultureArticles ADD Country NVARCHAR(20) NULL;
GO
-- Страна у мероприятий и публикаций берётся из их сообщества.
UPDATE dbo.Communities SET Country = CASE Name
    WHEN N'Манга-бункер' THEN N'Japan'
    WHEN N'Сигнал Сеула' THEN N'Korea'
    WHEN N'Клуб кассет Токио' THEN N'Japan'
    WHEN N'Комната ханок' THEN N'Korea'
    WHEN N'Энгава' THEN N'Japan'
    WHEN N'Цех косплея' THEN N'Japan'
    WHEN N'Вставь монету' THEN N'Korea'
    WHEN N'Неоновый кинозал' THEN N'China'
    WHEN N'Архив Харадзюку' THEN N'Japan'
    ELSE N'Japan' END
WHERE Country IS NULL;

UPDATE dbo.CultureArticles SET Country = CASE Title
    WHEN N'Почему фонари стоят у дорог храмов' THEN N'Japan'
    WHEN N'Ханбок: как читать цвета' THEN N'Korea'
    WHEN N'Лунный новый год за пределами Китая' THEN N'China'
    WHEN N'Как устроена подготовка айдолов' THEN N'Korea'
    WHEN N'Звуки и полутона манги' THEN N'Japan'
    WHEN N'Гонконгский экшен и его хореографы' THEN N'China'
    WHEN N'Обон: праздник возвращения предков' THEN N'Japan'
    WHEN N'Харадзюку и журналы уличной моды' THEN N'Japan'
    WHEN N'Рамэн: блюдо, которое путешествует' THEN N'Japan'
    WHEN N'Хангыль: алфавит с автором' THEN N'Korea'
    ELSE N'Japan' END
WHERE Country IS NULL;
GO
-- Новые сообщества, встречи, публикации и статьи для Китая и Индии.
IF NOT EXISTS (SELECT 1 FROM dbo.Communities WHERE Name = N'Четыре ветра')
BEGIN
    DECLARE @org1 INT = (SELECT MIN(Id) FROM dbo.Users WHERE Role = N'Organizer');
    DECLARE @org2 INT = (SELECT MAX(Id) FROM dbo.Users WHERE Role = N'Organizer');
    DECLARE @china INT, @india INT;

    INSERT INTO dbo.Communities (Name, Category, Country, ShortDescription, Description, CoverImageUrl, CreatedAt)
    VALUES (N'Четыре ветра', N'Gaming', N'China',
            N'Маджонг, настольные игры и китайская чайная культура.',
            N'Четыре ветра собираются за столом маджонга. Мы учим правила новичков, играем турниры и между партиями завариваем улун и пуэр по правилам гунфу-ча.

Наборы костей и чайная посуда есть на месте, нужно только желание играть.',
            N'/images/covers/c10.svg', DATEADD(day, -90, GETDATE()));
    SET @china = SCOPE_IDENTITY();

    INSERT INTO dbo.Communities (Name, Category, Country, ShortDescription, Description, CoverImageUrl, CreatedAt)
    VALUES (N'Болливуд-клуб', N'Asian Cinema', N'India',
            N'Индийское кино, танцы из фильмов и кухня с пряностями.',
            N'Болливуд-клуб смотрит индийские фильмы целиком, со всеми песнями. Мы разучиваем танцевальные номера, обсуждаем сюжеты и готовим блюда из фильмов.

Опыт не нужен: на первой встрече объясним, почему в индийском кино все поют.',
            N'/images/covers/c11.svg', DATEADD(day, -80, GETDATE()));
    SET @india = SCOPE_IDENTITY();

    INSERT INTO dbo.CommunityImages (CommunityId, ImageUrl, Caption) VALUES
        (@china, N'/images/gallery/c10_1.svg', N'Встреча в полном составе'),
        (@china, N'/images/gallery/c10_2.svg', N'За работой'),
        (@china, N'/images/gallery/c10_3.svg', N'Перерыв и разговоры'),
        (@china, N'/images/gallery/c10_4.svg', N'Финальный кадр вечера'),
        (@china, N'/images/gallery/c10_5.svg', N'Новички клуба'),
        (@china, N'/images/gallery/c10_6.svg', N'Детали крупным планом'),
        (@india, N'/images/gallery/c11_1.svg', N'Встреча в полном составе'),
        (@india, N'/images/gallery/c11_2.svg', N'За работой'),
        (@india, N'/images/gallery/c11_3.svg', N'Перерыв и разговоры'),
        (@india, N'/images/gallery/c11_4.svg', N'Финальный кадр вечера'),
        (@india, N'/images/gallery/c11_5.svg', N'Новички клуба'),
        (@india, N'/images/gallery/c11_6.svg', N'Детали крупным планом');

    INSERT INTO dbo.Meetings (Title, Description, Category, EventDate, Location, CoverImageUrl, AdditionalInfo, CommunityId, OrganizerId, CreatedAt) VALUES
        (N'Маджонг для новичков', N'Разбираем правила гонконгского маджонга и играем первые партии.', N'Gaming',
         DATEADD(hour, 18, CAST(CAST(DATEADD(day, 6, GETDATE()) AS DATE) AS DATETIME)), N'Москва, антикафе «Четыре ветра»',
         N'/images/events/e17.svg', N'Наборы костей есть на месте.', @china, @org2, GETDATE()),
        (N'Чайная церемония гунфу-ча', N'Завариваем пуэр и улун и разбираемся, зачем нужно столько маленьких чашек.', N'Gaming',
         DATEADD(hour, 17, CAST(CAST(DATEADD(day, 21, GETDATE()) AS DATE) AS DATETIME)), N'Москва, чайная «Тихий двор»',
         N'/images/events/e18.svg', NULL, @china, @org2, GETDATE()),
        (N'Болливуд: танцевальный интенсив', N'Учим связку из индийского кино за два часа и снимаем финальный проход.', N'Asian Cinema',
         DATEADD(hour, 16, CAST(CAST(DATEADD(day, 8, GETDATE()) AS DATE) AS DATETIME)), N'Москва, студия «Мумбаи»',
         N'/images/events/e19.svg', N'Опыт не нужен.', @india, @org1, GETDATE()),
        (N'Масала-кино: вечер фильма с песнями', N'Смотрим индийский блокбастер и подпеваем всем песням: слова будут на экране.', N'Asian Cinema',
         DATEADD(hour, 19, CAST(CAST(DATEADD(day, 17, GETDATE()) AS DATE) AS DATETIME)), N'Москва, кинозал «Неон»',
         N'/images/events/e20.svg', NULL, @india, @org1, GETDATE()),
        (N'Кулинарный вечер: чай масала и самоса', N'Готовим самосу и варим чай масала по семейному рецепту.', N'Asian Cinema',
         DATEADD(hour, 18, CAST(CAST(DATEADD(day, 30, GETDATE()) AS DATE) AS DATETIME)), N'Москва, кухня-студия «Сковородка»',
         N'/images/events/e21.svg', N'Фартуки выдаём.', @india, @org2, GETDATE());

    INSERT INTO dbo.Posts (Title, Content, ImageUrl, CommunityId, AuthorId, CreatedAt) VALUES
        (N'Купили второй набор маджонга', N'Теперь за вечер успевают сыграть два стола. Приходите, места хватит всем.',
         N'/images/gallery/c10_1.svg', @china, @org2, DATEADD(day, -2, GETDATE())),
        (N'Какой фильм смотрим в этом месяце', N'Выбрали фильм с самыми длинными песнями в истории клуба. Подпевать можно и нужно.',
         N'/images/gallery/c11_1.svg', @india, @org1, DATEADD(day, -1, GETDATE()));

    INSERT INTO dbo.CultureArticles (Title, Category, Country, Content, CoverImageUrl) VALUES
        (N'Болливуд: почему в кино все поют', N'Asian Cinema', N'India',
         N'Песни и танцы в индийском кино не украшение, а часть рассказа.

## Песня вместо диалога
Через песню герои признаются в любви, спорят и мечтают. Зритель ждёт эти номера не меньше, чем развязку.

## Закадровые певцы
Актёры обычно не поют сами: за них звучат известные певцы, которых знает вся страна.',
         N'/images/culture/a11.svg'),
        (N'Дивали: праздник огней', N'Traditional Festivals', N'India',
         N'Дивали отмечают осенью, и в эти дни дома и улицы украшают тысячами огней.

## Свет против тьмы
Праздник рассказывает о победе света над тьмой. Масляные лампы ставят на окна и пороги.

## Сладости и узоры
Семьи дарят друг другу сладости, а у входа рисуют узоры ранголи из цветного порошка.',
         N'/images/culture/a12.svg'),
        (N'Чай масала: специи в чашке', N'Food & Cuisine', N'India',
         N'Чай масала варят с молоком и пряностями: кардамоном, имбирём, корицей и гвоздикой.

## Уличный напиток
Его продают на вокзалах и перекрёстках, наливая в маленькие стаканчики.

## Рецепт у каждой семьи
Пропорции специй передаются в семье, поэтому одинакового чая масала не бывает.',
         N'/images/culture/a13.svg'),
        (N'Маджонг: игра четырёх ветров', N'Chinese Culture', N'China',
         N'Маджонг появился в Китае и стал одной из самых известных настольных игр Азии.

## Кости вместо карт
Играют 144 костями с иероглифами, бамбуком и кругами. Задача — первым собрать выигрышную комбинацию.

## Игра для компании
За столом всегда четверо, а каждому игроку соответствует сторона света.',
         N'/images/culture/a14.svg');
END
GO
IF COLUMNPROPERTY(OBJECT_ID(N'dbo.Communities'), N'Country', 'AllowsNull') = 1
    ALTER TABLE dbo.Communities ALTER COLUMN Country NVARCHAR(20) NOT NULL;
IF COLUMNPROPERTY(OBJECT_ID(N'dbo.CultureArticles'), N'Country', 'AllowsNull') = 1
    ALTER TABLE dbo.CultureArticles ALTER COLUMN Country NVARCHAR(20) NOT NULL;
GO
IF OBJECT_ID(N'dbo.CK_Communities_Country') IS NULL
    ALTER TABLE dbo.Communities ADD CONSTRAINT CK_Communities_Country CHECK (Country IN (N'Japan', N'Korea', N'China', N'India'));
IF OBJECT_ID(N'dbo.CK_CultureArticles_Country') IS NULL
    ALTER TABLE dbo.CultureArticles ADD CONSTRAINT CK_CultureArticles_Country CHECK (Country IN (N'Japan', N'Korea', N'China', N'India'));
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Communities_Country')
    CREATE INDEX IX_Communities_Country ON dbo.Communities(Country);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CultureArticles_Country')
    CREATE INDEX IX_CultureArticles_Country ON dbo.CultureArticles(Country);
GO
PRINT N'Страны добавлены.';
GO
