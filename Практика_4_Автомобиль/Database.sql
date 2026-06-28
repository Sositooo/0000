-- =====================================================================
--  СБОРКА АВТОМОБИЛЯ — скрипт создания локальной БД для SSMS
--  Это ТЕСТОВАЯ база для дома. На экзамене дадут свою — порядок тот же.
--  Как запустить: открыть SSMS -> New Query -> вставить -> Execute (F5).
-- =====================================================================

-- 1) Создаём базу (если уже есть — удаляем и пересоздаём, чтобы было чисто)
IF DB_ID('CarBuilderDB') IS NOT NULL
BEGIN
    ALTER DATABASE CarBuilderDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE CarBuilderDB;
END
GO
CREATE DATABASE CarBuilderDB;
GO
USE CarBuilderDB;
GO

-- 2) Таблица пользователей (для входа и регистрации)
--    Пароль хранится простым текстом — это учебный проект.
--    В реальном проекте пароль надо хешировать (например, BCrypt).
CREATE TABLE Users (
    Id        INT IDENTITY(1,1) PRIMARY KEY,  -- автономер
    Login     NVARCHAR(50)  NOT NULL,         -- логин
    Password  NVARCHAR(100) NOT NULL          -- пароль (открытым текстом — учебный проект)
);
GO

-- 3) Кузова (название + цена)
CREATE TABLE Bodies (
    Id      INT IDENTITY(1,1) PRIMARY KEY,
    Name    NVARCHAR(100) NOT NULL,           -- название кузова (Седан, Хэтчбек...)
    Price   DECIMAL(10,2) NOT NULL            -- цена
);
GO

-- 4) Двигатели (название + мощность + цена)
CREATE TABLE Engines (
    Id      INT IDENTITY(1,1) PRIMARY KEY,
    Name    NVARCHAR(100) NOT NULL,           -- название двигателя
    Power   INT NOT NULL,                     -- мощность, л.с.
    Price   DECIMAL(10,2) NOT NULL            -- цена
);
GO

-- 5) Трансмиссии (третий тип компонента: название + цена)
CREATE TABLE Transmissions (
    Id      INT IDENTITY(1,1) PRIMARY KEY,
    Name    NVARCHAR(100) NOT NULL,           -- название (Механика, Автомат...)
    Price   DECIMAL(10,2) NOT NULL            -- цена
);
GO

-- 6) Сохранённые сборки (кто собрал, как назвал, из каких компонентов)
CREATE TABLE Builds (
    Id              INT IDENTITY(1,1) PRIMARY KEY,
    UserId          INT NOT NULL,             -- автор сборки
    Name            NVARCHAR(150) NOT NULL,   -- название сборки
    BodyId          INT NOT NULL,             -- выбранный кузов
    EngineId        INT NOT NULL,             -- выбранный двигатель
    TransmissionId  INT NOT NULL,             -- выбранная трансмиссия
    Date            DATE NOT NULL,            -- когда собрана
    CONSTRAINT FK_Build_User         FOREIGN KEY (UserId)         REFERENCES Users(Id),
    CONSTRAINT FK_Build_Body         FOREIGN KEY (BodyId)         REFERENCES Bodies(Id),
    CONSTRAINT FK_Build_Engine       FOREIGN KEY (EngineId)       REFERENCES Engines(Id),
    CONSTRAINT FK_Build_Transmission FOREIGN KEY (TransmissionId) REFERENCES Transmissions(Id)
);
GO

-- 7) Наполняем тестовыми данными
INSERT INTO Users (Login, Password) VALUES
    (N'admin', N'admin'),
    (N'ivan',  N'1234');

INSERT INTO Bodies (Name, Price) VALUES
    (N'Седан',    500000.00),
    (N'Хэтчбек',  450000.00),
    (N'Внедорожник', 800000.00);

INSERT INTO Engines (Name, Power, Price) VALUES
    (N'1.6 литра',  120, 200000.00),
    (N'2.0 литра',  180, 350000.00),
    (N'3.0 турбо',  320, 700000.00);

INSERT INTO Transmissions (Name, Price) VALUES
    (N'Механика', 100000.00),
    (N'Автомат',  180000.00),
    (N'Робот',    150000.00);
GO

-- Пара готовых сборок (UserId/BodyId/EngineId/TransmissionId берём из вставленных выше,
-- они идут с Id=1,2,3...)
INSERT INTO Builds (UserId, Name, BodyId, EngineId, TransmissionId, Date) VALUES
    (1, N'Городской седан',  1, 1, 2, '2026-06-01'),   -- admin: Седан + 1.6 + Автомат
    (2, N'Злой внедорожник', 3, 3, 1, '2026-06-10');   -- ivan:  Внедорожник + 3.0 турбо + Механика
GO

PRINT 'Готово: база CarBuilderDB создана и заполнена.';
