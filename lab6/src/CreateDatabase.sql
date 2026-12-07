IF DB_ID(N'RentCenter28') IS NULL CREATE DATABASE RentCenter28;
GO
USE RentCenter28;
GO
IF OBJECT_ID(N'dbo.СекретныйВопрос', N'U') IS NULL
BEGIN
 CREATE TABLE dbo.СекретныйВопрос (
 КодСекретногоВопроса int IDENTITY(1,1) PRIMARY KEY,
 СекретныйВопрос nvarchar(100) NOT NULL);
END;
IF OBJECT_ID(N'dbo.Пользователь', N'U') IS NULL
BEGIN
 CREATE TABLE dbo.Пользователь (
 КодПользователя int IDENTITY(1,1) PRIMARY KEY,
 Фамилия nvarchar(50) NOT NULL, Имя nvarchar(50) NOT NULL,
 ЭлектроннаяПочта nvarchar(100) NOT NULL UNIQUE,
 Пароль nvarchar(200) NOT NULL, КодовоеСлово nvarchar(200) NOT NULL,
 ОтветНаСекретныйВопрос nvarchar(200) NOT NULL,
 Role nvarchar(20) NOT NULL DEFAULT N'User',
 КодСекретногоВопроса int NOT NULL REFERENCES dbo.СекретныйВопрос(КодСекретногоВопроса));
END;
IF NOT EXISTS (SELECT 1 FROM dbo.СекретныйВопрос)
 INSERT dbo.СекретныйВопрос(СекретныйВопрос) VALUES (N'Название любимого города?'),(N'Любимый цвет?');
GO

IF OBJECT_ID(N'dbo.ТорговаяТочка',N'U') IS NULL CREATE TABLE dbo.ТорговаяТочка(Id int IDENTITY PRIMARY KEY, Number nvarchar(max) NOT NULL, Floor int NOT NULL, Area decimal(10,2) NOT NULL, AirConditioner bit NOT NULL, DailyRate decimal(12,2) NOT NULL);
IF OBJECT_ID(N'dbo.Клиент',N'U') IS NULL CREATE TABLE dbo.Клиент(Id int IDENTITY PRIMARY KEY, Name nvarchar(max) NOT NULL, Address nvarchar(max) NOT NULL, Phone nvarchar(max) NOT NULL, Details nvarchar(max) NOT NULL, Contact nvarchar(max) NOT NULL);
IF OBJECT_ID(N'dbo.Договор',N'U') IS NULL CREATE TABLE dbo.Договор(Id int IDENTITY PRIMARY KEY, SpaceId int NOT NULL REFERENCES dbo.ТорговаяТочка(Id), ClientId int NOT NULL REFERENCES dbo.Клиент(Id), StartDate datetime2 NOT NULL, EndDate datetime2 NOT NULL);
IF OBJECT_ID(N'dbo.Платеж',N'U') IS NULL CREATE TABLE dbo.Платеж(Id int IDENTITY PRIMARY KEY, LeaseId int NOT NULL REFERENCES dbo.Договор(Id), Month datetime2 NOT NULL, PaidAt datetime2 NOT NULL, Amount decimal(12,2) NOT NULL);
GO
CREATE OR ALTER VIEW dbo.v_RentalFinance AS
SELECT l.Id AS LeaseId, c.Name AS ClientName, s.Number AS SpaceNumber, s.DailyRate,
CAST(COALESCE(SUM(p.Amount),0) AS decimal(18,2)) AS TotalPaid
FROM dbo.Договор l JOIN dbo.Клиент c ON c.Id=l.ClientId
JOIN dbo.ТорговаяТочка s ON s.Id=l.SpaceId
LEFT JOIN dbo.Платеж p ON p.LeaseId=l.Id
GROUP BY l.Id,c.Name,s.Number,s.DailyRate;
GO
