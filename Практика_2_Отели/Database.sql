-- =====================================================================
--  ОЦЕНКА ОТЕЛЕЙ — скрипт создания локальной БД для SSMS
--  Это ТЕСТОВАЯ база для дома. На экзамене дадут свою — порядок тот же.
--  Как запустить: открыть SSMS -> New Query -> вставить -> Execute (F5).
-- =====================================================================

-- 1) Создаём базу (если уже есть — удаляем и пересоздаём, чтобы было чисто)
IF DB_ID('HotelsDB') IS NOT NULL
BEGIN
    ALTER DATABASE HotelsDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE HotelsDB;
END
GO
CREATE DATABASE HotelsDB;
GO
USE HotelsDB;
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

-- 3) Таблица отелей
CREATE TABLE Hotels (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    Name         NVARCHAR(150) NOT NULL,      -- название отеля
    City         NVARCHAR(100) NOT NULL,      -- город
    Description  NVARCHAR(500) NULL           -- краткое описание
);
GO

-- 4) Таблица отзывов (кто, про какой отель, с отдельными оценками 1-5)
--    Каждый элемент оценивается отдельно: чистота, сервис, расположение.
CREATE TABLE Reviews (
    Id                 INT IDENTITY(1,1) PRIMARY KEY,
    HotelId            INT NOT NULL,           -- к какому отелю отзыв
    UserId             INT NOT NULL,           -- кто оставил
    CleanlinessRating  INT NOT NULL,           -- чистота (1-5)
    ServiceRating      INT NOT NULL,           -- сервис (1-5)
    LocationRating     INT NOT NULL,           -- расположение (1-5)
    Comment            NVARCHAR(1000) NULL,    -- текст отзыва
    Date               DATE NOT NULL,          -- дата отзыва
    CONSTRAINT FK_Review_Hotel FOREIGN KEY (HotelId) REFERENCES Hotels(Id),
    CONSTRAINT FK_Review_User  FOREIGN KEY (UserId)  REFERENCES Users(Id)
);
GO

-- 5) Наполняем тестовыми данными
INSERT INTO Users (Login, Password) VALUES
    (N'admin', N'admin'),
    (N'ivan',  N'1234'),
    (N'maria', N'qwerty');

INSERT INTO Hotels (Name, City, Description) VALUES
    (N'Гранд Отель',      N'Москва',        N'Пятизвёздочный отель в центре города'),
    (N'Морской бриз',     N'Сочи',          N'Отель на первой береговой линии'),
    (N'Уютный двор',      N'Казань',        N'Небольшой семейный отель рядом с кремлём'),
    (N'Горная вершина',   N'Красная Поляна', N'Отель для любителей горнолыжного отдыха');
GO

-- Пара отзывов (HotelId/UserId берём из вставленных выше: они пойдут с Id=1,2,3...)
INSERT INTO Reviews (HotelId, UserId, CleanlinessRating, ServiceRating, LocationRating, Comment, Date) VALUES
    (1, 2, 5, 4, 5, N'Отличный отель, всё понравилось!', '2026-06-01'),
    (1, 3, 4, 5, 4, N'Хороший сервис, чисто, рекомендую.', '2026-06-10'),
    (2, 2, 5, 5, 5, N'Прекрасный вид на море, вернёмся ещё.', '2026-06-15');
GO

PRINT 'Готово: база HotelsDB создана и заполнена.';
