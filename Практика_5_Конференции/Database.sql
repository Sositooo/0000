-- =====================================================================
--  РЕГИСТРАЦИЯ НА КОНФЕРЕНЦИИ — скрипт создания локальной БД для SSMS
--  Это ТЕСТОВАЯ база для дома. На экзамене дадут свою — порядок тот же.
--  Как запустить: открыть SSMS -> New Query -> вставить -> Execute (F5).
-- =====================================================================

-- 1) Создаём базу (если уже есть — удаляем и пересоздаём, чтобы было чисто)
IF DB_ID('ConferencesDB') IS NOT NULL
BEGIN
    ALTER DATABASE ConferencesDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ConferencesDB;
END
GO
CREATE DATABASE ConferencesDB;
GO
USE ConferencesDB;
GO

-- 2) Таблица пользователей (профили — нужны для АВТОЗАПОЛНЕНИЯ по логину)
CREATE TABLE Users (
    Id        INT IDENTITY(1,1) PRIMARY KEY,  -- автономер
    Login     NVARCHAR(50)  NOT NULL,         -- логин (по нему подставляем данные)
    FullName  NVARCHAR(100) NOT NULL,         -- ФИО пользователя
    Email     NVARCHAR(100) NOT NULL          -- e-mail
);
GO

-- 3) Таблица конференций (что, когда и где проходит)
CREATE TABLE Conferences (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    Title        NVARCHAR(150) NOT NULL,       -- название конференции
    Date         DATE NOT NULL,                -- дата проведения (тип DATE — без времени)
    Location     NVARCHAR(150) NOT NULL,       -- место проведения
    Description  NVARCHAR(500) NULL            -- описание (может не быть)
);
GO

-- 4) Таблица регистраций (кто на какую конференцию записался)
--    UserId может быть NULL — регистрация без привязки к профилю (ввели ФИО/email руками)
CREATE TABLE Registrations (
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    ConferenceId  INT NOT NULL,                -- на какую конференцию
    UserId        INT NULL,                    -- какой пользователь (может не быть)
    FullName      NVARCHAR(100) NOT NULL,      -- ФИО участника
    Email         NVARCHAR(100) NOT NULL,      -- e-mail участника
    Date          DATETIME NOT NULL DEFAULT GETDATE(),  -- когда зарегистрировался
    CONSTRAINT FK_Reg_Conference FOREIGN KEY (ConferenceId) REFERENCES Conferences(Id),
    CONSTRAINT FK_Reg_User       FOREIGN KEY (UserId)       REFERENCES Users(Id)
);
GO

-- 5) Наполняем тестовыми данными

-- Пользователи (по логину подставятся ФИО и Email на странице регистрации)
INSERT INTO Users (Login, FullName, Email) VALUES
    (N'ivanov', N'Иванов Иван Иванович',   N'ivanov@mail.ru'),
    (N'petrova', N'Петрова Анна Сергеевна', N'petrova@mail.ru'),
    (N'sidorov', N'Сидоров Пётр Петрович',  N'sidorov@mail.ru');
GO

-- Конференции на КОНКРЕТНЫЕ даты.
-- В календаре приложения выбери одну из этих дат, чтобы увидеть конференции.
-- (даты захардкожены, потому что в SQL-скрипте надёжно вычислить "сегодня" нельзя)
INSERT INTO Conferences (Title, Date, Location, Description) VALUES
    (N'IT-Конференция 2026',        '2026-07-01', N'Москва, Экспоцентр',     N'Современные технологии разработки.'),
    (N'Веб-разработка сегодня',     '2026-07-01', N'Санкт-Петербург, Ленэкспо', N'Frontend и backend, тренды года.'),
    (N'Базы данных и аналитика',    '2026-07-15', N'Казань, IT-парк',        N'SQL, NoSQL, хранилища данных.'),
    (N'Искусственный интеллект',    '2026-08-10', N'Новосибирск, Технопарк', N'Машинное обучение на практике.');
GO

-- Пара готовых регистраций (для примера на странице "Профили и конференции")
-- ConferenceId/UserId = 1,2,3 — это первые строки соответствующих таблиц (IDENTITY с 1)
INSERT INTO Registrations (ConferenceId, UserId, FullName, Email) VALUES
    (1, 1, N'Иванов Иван Иванович',   N'ivanov@mail.ru'),
    (3, 2, N'Петрова Анна Сергеевна', N'petrova@mail.ru');
GO

PRINT 'Готово: база ConferencesDB создана и заполнена.';
