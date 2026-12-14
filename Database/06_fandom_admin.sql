-- AKARI, версия 2: Фандом, теги, избранное, администратор, удаление и восстановление аккаунта.
-- Скрипт можно запускать повторно.
USE MeetingsDb;
GO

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
