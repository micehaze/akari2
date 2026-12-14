-- AKARI: установка базы на хостинге (MonsterASP и любой другой SQL Server).
-- Базу создаёт панель хостинга, поэтому здесь нет CREATE DATABASE и USE.
-- Выполните этот файл целиком, подключившись к своей базе.
SET QUOTED_IDENTIFIER ON;
GO
-- ===== 02_create_tables.sql =====
-- 02. Таблицы, первичные ключи, проверочные ограничения.
SET QUOTED_IDENTIFIER ON;
GO
IF OBJECT_ID(N'dbo.Users') IS NULL
CREATE TABLE dbo.Users (
    Id            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    Username      NVARCHAR(40)  NOT NULL,
    Email         NVARCHAR(256) NOT NULL,
    PasswordHash  NVARCHAR(256) NOT NULL,
    Role          NVARCHAR(20)  NOT NULL CONSTRAINT DF_Users_Role DEFAULT N'User',
    AvatarUrl     NVARCHAR(400) NULL,
    Bio           NVARCHAR(500) NULL,
    CreatedAt     DATETIME      NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT GETDATE(),
    CONSTRAINT CK_Users_Role CHECK (Role IN (N'User', N'Organizer'))
);
GO
IF OBJECT_ID(N'dbo.Communities') IS NULL
CREATE TABLE dbo.Communities (
    Id               INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Communities PRIMARY KEY,
    Name             NVARCHAR(120) NOT NULL,
    Category         NVARCHAR(40)  NOT NULL,
    ShortDescription NVARCHAR(300) NOT NULL,
    Description      NVARCHAR(MAX) NOT NULL,
    CoverImageUrl    NVARCHAR(400) NOT NULL,
    CreatedAt        DATETIME      NOT NULL CONSTRAINT DF_Communities_CreatedAt DEFAULT GETDATE()
);
GO
IF OBJECT_ID(N'dbo.CommunityImages') IS NULL
CREATE TABLE dbo.CommunityImages (
    Id          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CommunityImages PRIMARY KEY,
    CommunityId INT           NOT NULL,
    ImageUrl    NVARCHAR(400) NOT NULL,
    Caption     NVARCHAR(200) NULL,
    CreatedAt   DATETIME      NOT NULL CONSTRAINT DF_CommunityImages_CreatedAt DEFAULT GETDATE()
);
GO
-- Category и AdditionalInfo дополняют схему из PRD п. 7.4:
-- их требуют форма Create Event (п. 4.2) и фильтры календаря (п. 3.5).
IF OBJECT_ID(N'dbo.Meetings') IS NULL
CREATE TABLE dbo.Meetings (
    Id             INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Meetings PRIMARY KEY,
    Title          NVARCHAR(160)  NOT NULL,
    Description    NVARCHAR(MAX)  NOT NULL,
    Category       NVARCHAR(40)   NOT NULL,
    EventDate      DATETIME       NOT NULL,
    Location       NVARCHAR(200)  NOT NULL,
    CoverImageUrl  NVARCHAR(400)  NOT NULL,
    AdditionalInfo NVARCHAR(1000) NULL,
    CommunityId    INT            NOT NULL,
    OrganizerId    INT            NOT NULL,
    CreatedAt      DATETIME       NOT NULL CONSTRAINT DF_Meetings_CreatedAt DEFAULT GETDATE()
);
GO
IF OBJECT_ID(N'dbo.Registrations') IS NULL
CREATE TABLE dbo.Registrations (
    Id               INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Registrations PRIMARY KEY,
    UserId           INT      NOT NULL,
    MeetingId        INT      NOT NULL,
    RegistrationDate DATETIME NOT NULL CONSTRAINT DF_Registrations_Date DEFAULT GETDATE(),
    CONSTRAINT UQ_Registrations_User_Meeting UNIQUE (UserId, MeetingId)
);
GO
IF OBJECT_ID(N'dbo.Posts') IS NULL
CREATE TABLE dbo.Posts (
    Id          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Posts PRIMARY KEY,
    Title       NVARCHAR(160) NOT NULL,
    Content     NVARCHAR(MAX) NOT NULL,
    ImageUrl    NVARCHAR(400) NULL,
    CommunityId INT           NULL,
    AuthorId    INT           NOT NULL,
    CreatedAt   DATETIME      NOT NULL CONSTRAINT DF_Posts_CreatedAt DEFAULT GETDATE(),
    UpdatedAt   DATETIME      NULL
);
GO
IF OBJECT_ID(N'dbo.CultureArticles') IS NULL
CREATE TABLE dbo.CultureArticles (
    Id            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CultureArticles PRIMARY KEY,
    Title         NVARCHAR(200) NOT NULL,
    Category      NVARCHAR(60)  NOT NULL,
    Content       NVARCHAR(MAX) NOT NULL,
    CoverImageUrl NVARCHAR(400) NOT NULL,
    CreatedAt     DATETIME      NOT NULL CONSTRAINT DF_CultureArticles_CreatedAt DEFAULT GETDATE()
);
GO
-- DisplayDate допускает NULL: NULL значит «факт ещё не показывался».
IF OBJECT_ID(N'dbo.DailyFacts') IS NULL
CREATE TABLE dbo.DailyFacts (
    Id          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DailyFacts PRIMARY KEY,
    Title       NVARCHAR(160) NOT NULL,
    Content     NVARCHAR(MAX) NOT NULL,
    Category    NVARCHAR(60)  NOT NULL,
    ImageUrl    NVARCHAR(400) NULL,
    DisplayDate DATE          NULL
);
GO
GO

-- ===== 03_constraints_indexes.sql =====
-- 03. Внешние ключи и индексы. Правила удаления — PRD, раздел 11.
SET QUOTED_IDENTIFIER ON;
GO
IF OBJECT_ID(N'dbo.FK_CommunityImages_Communities') IS NULL
ALTER TABLE dbo.CommunityImages ADD CONSTRAINT FK_CommunityImages_Communities
    FOREIGN KEY (CommunityId) REFERENCES dbo.Communities(Id) ON DELETE CASCADE;

-- Сообщество с мероприятиями удалить нельзя: сначала нужно разобрать его мероприятия.
IF OBJECT_ID(N'dbo.FK_Meetings_Communities') IS NULL
ALTER TABLE dbo.Meetings ADD CONSTRAINT FK_Meetings_Communities
    FOREIGN KEY (CommunityId) REFERENCES dbo.Communities(Id) ON DELETE NO ACTION;

IF OBJECT_ID(N'dbo.FK_Meetings_Users') IS NULL
ALTER TABLE dbo.Meetings ADD CONSTRAINT FK_Meetings_Users
    FOREIGN KEY (OrganizerId) REFERENCES dbo.Users(Id) ON DELETE NO ACTION;

-- Удаление мероприятия удаляет его регистрации.
IF OBJECT_ID(N'dbo.FK_Registrations_Meetings') IS NULL
ALTER TABLE dbo.Registrations ADD CONSTRAINT FK_Registrations_Meetings
    FOREIGN KEY (MeetingId) REFERENCES dbo.Meetings(Id) ON DELETE CASCADE;

IF OBJECT_ID(N'dbo.FK_Registrations_Users') IS NULL
ALTER TABLE dbo.Registrations ADD CONSTRAINT FK_Registrations_Users
    FOREIGN KEY (UserId) REFERENCES dbo.Users(Id) ON DELETE CASCADE;

-- Публикация переживает сообщество: связь обнуляется.
IF OBJECT_ID(N'dbo.FK_Posts_Communities') IS NULL
ALTER TABLE dbo.Posts ADD CONSTRAINT FK_Posts_Communities
    FOREIGN KEY (CommunityId) REFERENCES dbo.Communities(Id) ON DELETE SET NULL;

IF OBJECT_ID(N'dbo.FK_Posts_Users') IS NULL
ALTER TABLE dbo.Posts ADD CONSTRAINT FK_Posts_Users
    FOREIGN KEY (AuthorId) REFERENCES dbo.Users(Id) ON DELETE NO ACTION;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UQ_Users_Username')
    CREATE UNIQUE INDEX UQ_Users_Username ON dbo.Users(Username);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UQ_Users_Email')
    CREATE UNIQUE INDEX UQ_Users_Email ON dbo.Users(Email);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Communities_Category')
    CREATE INDEX IX_Communities_Category ON dbo.Communities(Category);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CommunityImages_CommunityId')
    CREATE INDEX IX_CommunityImages_CommunityId ON dbo.CommunityImages(CommunityId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Meetings_EventDate')
    CREATE INDEX IX_Meetings_EventDate ON dbo.Meetings(EventDate) INCLUDE (Category, CommunityId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Meetings_CommunityId')
    CREATE INDEX IX_Meetings_CommunityId ON dbo.Meetings(CommunityId, EventDate);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Meetings_OrganizerId')
    CREATE INDEX IX_Meetings_OrganizerId ON dbo.Meetings(OrganizerId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Registrations_MeetingId')
    CREATE INDEX IX_Registrations_MeetingId ON dbo.Registrations(MeetingId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Posts_CommunityId')
    CREATE INDEX IX_Posts_CommunityId ON dbo.Posts(CommunityId, CreatedAt DESC);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Posts_AuthorId')
    CREATE INDEX IX_Posts_AuthorId ON dbo.Posts(AuthorId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CultureArticles_Category')
    CREATE INDEX IX_CultureArticles_Category ON dbo.CultureArticles(Category);
-- Один факт на дату: защита от гонки, когда первые запросы дня приходят одновременно.
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UQ_DailyFacts_DisplayDate')
    CREATE UNIQUE INDEX UQ_DailyFacts_DisplayDate ON dbo.DailyFacts(DisplayDate) WHERE DisplayDate IS NOT NULL;
GO
GO

-- ===== 04_seed_data.sql =====
-- 04. Демонстрационные данные. СГЕНЕРИРОВАНО tools/gen_assets.py, править там.
-- Даты мероприятий считаются от текущего дня, поэтому календарь всегда заполнен.
-- Пароль всех демо-аккаунтов: Akari!2026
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
GO

-- ===== 05_countries.sql =====
-- 05. Страны: фильтр по Японии, Корее, Китаю и Индии во всех разделах.
-- Запускать после 01–04. Скрипт можно запускать повторно: уже сделанное он пропускает.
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
GO

-- ===== 06_fandom_admin.sql =====
-- AKARI, версия 2: Фандом, теги, избранное, администратор, удаление и восстановление аккаунта.
-- Скрипт можно запускать повторно.
IF COL_LENGTH('dbo.Users', 'IsDeleted') IS NULL
    ALTER TABLE dbo.Users ADD IsDeleted BIT NOT NULL CONSTRAINT DF_Users_IsDeleted DEFAULT 0;
IF COL_LENGTH('dbo.Users', 'DeletedAt') IS NULL
    ALTER TABLE dbo.Users ADD DeletedAt DATETIME NULL;
IF COL_LENGTH('dbo.Users', 'RecoveryHash') IS NULL
    ALTER TABLE dbo.Users ADD RecoveryHash NVARCHAR(256) NULL;
GO

IF OBJECT_ID('dbo.CK_Users_Role', 'C') IS NOT NULL
    ALTER TABLE dbo.Users DROP CONSTRAINT CK_Users_Role;
ALTER TABLE dbo.Users ADD CONSTRAINT CK_Users_Role CHECK (Role IN (N'User', N'Organizer', N'Admin'));
GO

IF OBJECT_ID('dbo.Tags', 'U') IS NULL
CREATE TABLE dbo.Tags
(
    Id    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Tags PRIMARY KEY,
    Name  NVARCHAR(30)      NOT NULL CONSTRAINT UQ_Tags_Name UNIQUE
);
GO

IF OBJECT_ID('dbo.MeetingTags', 'U') IS NULL
CREATE TABLE dbo.MeetingTags
(
    MeetingId INT NOT NULL CONSTRAINT FK_MeetingTags_Meetings REFERENCES dbo.Meetings(Id) ON DELETE CASCADE,
    TagId     INT NOT NULL CONSTRAINT FK_MeetingTags_Tags REFERENCES dbo.Tags(Id) ON DELETE CASCADE,
    CONSTRAINT PK_MeetingTags PRIMARY KEY (MeetingId, TagId)
);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_MeetingTags_TagId')
    CREATE INDEX IX_MeetingTags_TagId ON dbo.MeetingTags(TagId);
GO

IF OBJECT_ID('dbo.Favorites', 'U') IS NULL
CREATE TABLE dbo.Favorites
(
    UserId    INT      NOT NULL CONSTRAINT FK_Favorites_Users REFERENCES dbo.Users(Id) ON DELETE CASCADE,
    MeetingId INT      NOT NULL CONSTRAINT FK_Favorites_Meetings REFERENCES dbo.Meetings(Id) ON DELETE CASCADE,
    CreatedAt DATETIME NOT NULL CONSTRAINT DF_Favorites_CreatedAt DEFAULT GETDATE(),
    CONSTRAINT PK_Favorites PRIMARY KEY (UserId, MeetingId)
);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Favorites_MeetingId')
    CREATE INDEX IX_Favorites_MeetingId ON dbo.Favorites(MeetingId);
GO

-- Теги и их привязка к демо-мероприятиям: по категории и по словам в названии.
IF NOT EXISTS (SELECT 1 FROM dbo.Tags)
BEGIN
    INSERT INTO dbo.Tags (Name) VALUES
        (N'аниме'), (N'манга'), (N'k-pop'), (N'j-pop'), (N'танцы'), (N'ретро'), (N'косплей'), (N'фото'),
        (N'игры'), (N'турнир'), (N'кино'), (N'еда'), (N'чай'), (N'традиции'), (N'мода'), (N'обмен'),
        (N'фестиваль'), (N'новичкам'), (N'болливуд'), (N'настолки');

    DECLARE @rules TABLE (Tag NVARCHAR(30), Cat NVARCHAR(40) NULL, Word NVARCHAR(40) NULL);
    INSERT INTO @rules (Tag, Cat, Word) VALUES
        (N'аниме', N'Anime & Manga', NULL), (N'аниме', NULL, N'%аниме%'),
        (N'манга', NULL, N'%манга%'),
        (N'k-pop', N'K-pop', NULL),
        (N'j-pop', N'J-pop', NULL),
        (N'танцы', NULL, N'%dance%'), (N'танцы', NULL, N'%хорео%'), (N'танцы', NULL, N'%танц%'),
        (N'ретро', NULL, N'%касс%'), (N'ретро', NULL, N'%сити-поп%'), (N'ретро', NULL, N'%ретро%'),
        (N'косплей', N'Cosplay', NULL),
        (N'фото', NULL, N'%фото%'),
        (N'игры', N'Gaming', NULL),
        (N'турнир', NULL, N'%турнир%'),
        (N'кино', N'Asian Cinema', NULL), (N'кино', NULL, N'%кино%'), (N'кино', NULL, N'%фильм%'),
        (N'еда', NULL, N'%кимчи%'), (N'еда', NULL, N'%самос%'), (N'еда', NULL, N'%кулинар%'),
        (N'чай', NULL, N'%чай%'),
        (N'традиции', N'Japanese Culture', NULL), (N'традиции', N'Korean Culture', NULL), (N'традиции', NULL, N'%церемони%'),
        (N'мода', N'Asian Fashion', NULL),
        (N'обмен', NULL, N'%своп%'), (N'обмен', NULL, N'%обмен%'),
        (N'фестиваль', NULL, N'%фестиваль%'),
        (N'новичкам', NULL, N'%новичк%'), (N'новичкам', NULL, N'%интенсив%'), (N'новичкам', NULL, N'%открытый%'),
        (N'болливуд', NULL, N'%болливуд%'), (N'болливуд', NULL, N'%масала%'),
        (N'настолки', NULL, N'%маджонг%'), (N'настолки', NULL, N'%ют-нори%');

    -- В правилах кино есть «Asian Cinema», а кулинарный вечер тоже в этой категории: кино ему не нужно.
    INSERT INTO dbo.MeetingTags (MeetingId, TagId)
    SELECT DISTINCT m.Id, t.Id
    FROM dbo.Meetings m
    JOIN @rules r ON (r.Cat IS NOT NULL AND m.Category = r.Cat) OR (r.Word IS NOT NULL AND m.Title LIKE r.Word)
    JOIN dbo.Tags t ON t.Name = r.Tag
    WHERE NOT (t.Name = N'кино' AND m.Title LIKE N'%кулинар%');
END;
GO

-- Демо-избранное: у каждого участника по три ближайшие встречи.
IF NOT EXISTS (SELECT 1 FROM dbo.Favorites)
    INSERT INTO dbo.Favorites (UserId, MeetingId, CreatedAt)
    SELECT u.Id, m.Id, GETDATE()
    FROM dbo.Users u
    CROSS APPLY (SELECT TOP (3) Id FROM dbo.Meetings WHERE EventDate >= GETDATE() ORDER BY (Id * 7 + u.Id * 3) % 11, EventDate) m
    WHERE u.Role = N'User';
GO

-- Администратор. Пароль тот же, что у демо-аккаунтов: Akari!2026.
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'admin_akari')
    INSERT INTO dbo.Users (Username, Email, PasswordHash, Role, AvatarUrl, Bio, CreatedAt)
    VALUES (N'admin_akari', N'admin@akari.demo',
            N'pbkdf2-sha256$600000$aPuqBNUHbg54jJAEABnVmA==$K79kIuyV8qbtObj3i7eE0S0NW6uQd8f7UXDZVBvI2w8=',
            N'Admin', N'/images/avatars/u2.svg', N'Следит за порядком и зажигает новые фонари.', GETDATE());
GO
GO
-- ===== 07_tickets_reviews_moderation.sql =====
-- AKARI, версия 3: билеты с QR-кодом и отметка «пришёл», сброс пароля по письму,
-- отзывы и фото после встречи, модерация (скрытие и жалобы).
-- Скрипт можно запускать повторно.
-- Модерация: скрытые мероприятия и публикации не видны на сайте, но остаются в базе.
IF COL_LENGTH('dbo.Meetings', 'IsHidden') IS NULL
    ALTER TABLE dbo.Meetings ADD IsHidden BIT NOT NULL CONSTRAINT DF_Meetings_IsHidden DEFAULT 0;
IF COL_LENGTH('dbo.Posts', 'IsHidden') IS NULL
    ALTER TABLE dbo.Posts ADD IsHidden BIT NOT NULL CONSTRAINT DF_Posts_IsHidden DEFAULT 0;
GO

-- Билет: код для QR и отметка «пришёл». Код создаёт сама база при записи.
IF COL_LENGTH('dbo.Registrations', 'TicketCode') IS NULL
    ALTER TABLE dbo.Registrations ADD TicketCode NVARCHAR(16) NULL;
IF COL_LENGTH('dbo.Registrations', 'CheckedInAt') IS NULL
    ALTER TABLE dbo.Registrations ADD CheckedInAt DATETIME NULL;
GO
UPDATE dbo.Registrations SET TicketCode = UPPER(LEFT(REPLACE(CONVERT(NVARCHAR(36), NEWID()), '-', ''), 10))
WHERE TicketCode IS NULL;
IF NOT EXISTS (SELECT 1 FROM sys.default_constraints WHERE name = 'DF_Registrations_TicketCode')
    ALTER TABLE dbo.Registrations ADD CONSTRAINT DF_Registrations_TicketCode
        DEFAULT (UPPER(LEFT(REPLACE(CONVERT(NVARCHAR(36), NEWID()), '-', ''), 10))) FOR TicketCode;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UQ_Registrations_TicketCode')
    CREATE UNIQUE INDEX UQ_Registrations_TicketCode ON dbo.Registrations(TicketCode) WHERE TicketCode IS NOT NULL;
GO

-- Сброс пароля по ссылке из письма. В базе только хеш токена, ссылка живёт 1 час и срабатывает один раз.
IF OBJECT_ID('dbo.PasswordResets', 'U') IS NULL
CREATE TABLE dbo.PasswordResets
(
    Id        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PasswordResets PRIMARY KEY,
    UserId    INT          NOT NULL CONSTRAINT FK_PasswordResets_Users REFERENCES dbo.Users(Id) ON DELETE CASCADE,
    TokenHash NVARCHAR(64) NOT NULL,
    ExpiresAt DATETIME     NOT NULL,
    UsedAt    DATETIME     NULL,
    CreatedAt DATETIME     NOT NULL CONSTRAINT DF_PasswordResets_CreatedAt DEFAULT GETDATE()
);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_PasswordResets_UserId')
    CREATE INDEX IX_PasswordResets_UserId ON dbo.PasswordResets(UserId);
GO

-- Отзывы после встречи: один отзыв от участника на встречу.
IF OBJECT_ID('dbo.MeetingReviews', 'U') IS NULL
CREATE TABLE dbo.MeetingReviews
(
    Id        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_MeetingReviews PRIMARY KEY,
    MeetingId INT            NOT NULL CONSTRAINT FK_MeetingReviews_Meetings REFERENCES dbo.Meetings(Id) ON DELETE CASCADE,
    UserId    INT            NOT NULL CONSTRAINT FK_MeetingReviews_Users REFERENCES dbo.Users(Id) ON DELETE CASCADE,
    Rating    TINYINT        NOT NULL CONSTRAINT CK_MeetingReviews_Rating CHECK (Rating BETWEEN 1 AND 5),
    Text      NVARCHAR(1000) NOT NULL,
    IsHidden  BIT            NOT NULL CONSTRAINT DF_MeetingReviews_IsHidden DEFAULT 0,
    CreatedAt DATETIME       NOT NULL CONSTRAINT DF_MeetingReviews_CreatedAt DEFAULT GETDATE(),
    CONSTRAINT UQ_MeetingReviews_Meeting_User UNIQUE (MeetingId, UserId)
);
GO

-- Фото после встречи: участники и организатор.
IF OBJECT_ID('dbo.MeetingPhotos', 'U') IS NULL
CREATE TABLE dbo.MeetingPhotos
(
    Id        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_MeetingPhotos PRIMARY KEY,
    MeetingId INT           NOT NULL CONSTRAINT FK_MeetingPhotos_Meetings REFERENCES dbo.Meetings(Id) ON DELETE CASCADE,
    UserId    INT           NOT NULL CONSTRAINT FK_MeetingPhotos_Users REFERENCES dbo.Users(Id) ON DELETE CASCADE,
    ImageUrl  NVARCHAR(400) NOT NULL,
    Caption   NVARCHAR(200) NULL,
    IsHidden  BIT           NOT NULL CONSTRAINT DF_MeetingPhotos_IsHidden DEFAULT 0,
    CreatedAt DATETIME      NOT NULL CONSTRAINT DF_MeetingPhotos_CreatedAt DEFAULT GETDATE()
);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_MeetingPhotos_MeetingId')
    CREATE INDEX IX_MeetingPhotos_MeetingId ON dbo.MeetingPhotos(MeetingId);
GO

-- Жалобы пользователей. Цель жалобы задаётся типом и номером, поэтому внешнего ключа на неё нет.
IF OBJECT_ID('dbo.Reports', 'U') IS NULL
CREATE TABLE dbo.Reports
(
    Id         INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Reports PRIMARY KEY,
    ReporterId INT           NOT NULL CONSTRAINT FK_Reports_Users REFERENCES dbo.Users(Id) ON DELETE CASCADE,
    TargetType NVARCHAR(10)  NOT NULL CONSTRAINT CK_Reports_TargetType CHECK (TargetType IN (N'Meeting', N'Post', N'Review', N'Photo')),
    TargetId   INT           NOT NULL,
    Reason     NVARCHAR(500) NOT NULL,
    Status     NVARCHAR(12)  NOT NULL CONSTRAINT DF_Reports_Status DEFAULT N'Open'
                             CONSTRAINT CK_Reports_Status CHECK (Status IN (N'Open', N'Resolved', N'Dismissed')),
    CreatedAt  DATETIME      NOT NULL CONSTRAINT DF_Reports_CreatedAt DEFAULT GETDATE(),
    ResolvedAt DATETIME      NULL
);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Reports_Status')
    CREATE INDEX IX_Reports_Status ON dbo.Reports(Status, CreatedAt DESC);
GO

-- Демо: отзывы и фото на прошедших встречах от тех, кто на них записывался, и одна жалоба.
IF NOT EXISTS (SELECT 1 FROM dbo.MeetingReviews)
BEGIN
    DECLARE @texts TABLE (N INT, Rating TINYINT, Text NVARCHAR(1000));
    INSERT INTO @texts VALUES
        (0, 5, N'Очень тёплая встреча, ушли с новыми друзьями и списком того, что посмотреть.'),
        (1, 5, N'Организатор всё продумал: чай, музыка, никто не скучал. Приду ещё.'),
        (2, 4, N'Было здорово, только к концу стало тесно. В следующий раз нужна комната побольше.'),
        (3, 5, N'Лучший вечер месяца. Спасибо всем, кто пришёл!');
    INSERT INTO dbo.MeetingReviews (MeetingId, UserId, Rating, Text, CreatedAt)
    SELECT r.MeetingId, r.UserId, t.Rating, t.Text, DATEADD(HOUR, 20, m.EventDate)
    FROM (SELECT TOP (8) r.MeetingId, r.UserId, ROW_NUMBER() OVER (ORDER BY r.Id) AS N
          FROM dbo.Registrations r JOIN dbo.Meetings m ON m.Id = r.MeetingId
          WHERE m.EventDate < GETDATE() ORDER BY r.Id) r
    JOIN dbo.Meetings m ON m.Id = r.MeetingId
    JOIN @texts t ON t.N = r.N % 4;

    INSERT INTO dbo.MeetingPhotos (MeetingId, UserId, ImageUrl, Caption, CreatedAt)
    SELECT TOP (12) r.MeetingId, r.UserId,
           CONCAT(N'/images/gallery/c', m.CommunityId, N'_', 1 + (ROW_NUMBER() OVER (ORDER BY r.Id) % 6), N'.svg'),
           N'Кадр со встречи', DATEADD(HOUR, 22, m.EventDate)
    FROM dbo.Registrations r JOIN dbo.Meetings m ON m.Id = r.MeetingId
    WHERE m.EventDate < GETDATE()
    ORDER BY r.Id;

    UPDATE TOP (6) r SET CheckedInAt = DATEADD(MINUTE, 5, m.EventDate)
    FROM dbo.Registrations r JOIN dbo.Meetings m ON m.Id = r.MeetingId
    WHERE m.EventDate < GETDATE();
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Reports)
    INSERT INTO dbo.Reports (ReporterId, TargetType, TargetId, Reason, CreatedAt)
    SELECT TOP (1) u.Id, N'Meeting', m.Id, N'В описании неверный адрес: зал переехал в соседнее здание.', GETDATE()
    FROM dbo.Users u CROSS JOIN dbo.Meetings m
    WHERE u.Role = N'User' AND m.EventDate >= GETDATE()
    ORDER BY u.Id, m.EventDate;
GO
