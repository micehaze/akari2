-- 02. Таблицы, первичные ключи, проверочные ограничения.
USE MeetingsDb;
GO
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
