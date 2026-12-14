-- 03. Внешние ключи и индексы. Правила удаления — PRD, раздел 11.
USE MeetingsDb;
GO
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
