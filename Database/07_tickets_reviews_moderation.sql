-- AKARI, версия 3: билеты с QR-кодом и отметка «пришёл», сброс пароля по письму,
-- отзывы и фото после встречи, модерация (скрытие и жалобы).
-- Скрипт можно запускать повторно.
USE MeetingsDb;
GO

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
