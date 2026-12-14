-- 01. Создание базы данных. Запускать на master.
SET QUOTED_IDENTIFIER ON;
IF DB_ID(N'MeetingsDb') IS NULL
    CREATE DATABASE MeetingsDb COLLATE Cyrillic_General_100_CI_AS;
GO
