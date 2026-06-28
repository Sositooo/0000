-- =====================================================================
--  СТОЛОВАЯ — скрипт создания локальной БД для SSMS
--  Это ТЕСТОВАЯ база для дома. На экзамене дадут свою — порядок тот же.
--  Как запустить: открыть SSMS -> New Query -> вставить -> Execute (F5).
-- =====================================================================

-- 1) Создаём базу (если уже есть — удаляем и пересоздаём, чтобы было чисто)
IF DB_ID('CanteenDB') IS NOT NULL
BEGIN
    ALTER DATABASE CanteenDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE CanteenDB;
END
GO
CREATE DATABASE CanteenDB;
GO
USE CanteenDB;
GO

-- 2) Таблица блюд. Type — тип блюда строкой: 'Суп' / 'Второе' / 'Салат' / 'Напиток'
CREATE TABLE Dishes (
    Id        INT IDENTITY(1,1) PRIMARY KEY,  -- автономер
    Name      NVARCHAR(100) NOT NULL,         -- название блюда
    Type      NVARCHAR(20)  NOT NULL,         -- тип: Суп/Второе/Салат/Напиток
    Price     DECIMAL(10,2) NOT NULL          -- цена за порцию
);
GO

-- 3) Таблица готовых комбо (собранный заранее набор за одну цену)
CREATE TABLE Combos (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    Name      NVARCHAR(100) NOT NULL,         -- название комбо
    Price     DECIMAL(10,2) NOT NULL          -- цена комбо
);
GO

-- 4) Таблица мест в зале. IsOccupied — занято место или нет
CREATE TABLE Seats (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Number      INT NOT NULL,                 -- номер места (для показа гостю)
    IsOccupied  BIT NOT NULL DEFAULT 0        -- 0 = свободно, 1 = занято
);
GO

-- 5) Таблица оформленных заказов (какой поднос, на какое место, как оплатили)
CREATE TABLE Orders (
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    SeatId        INT NOT NULL,               -- на какое место сел гость
    TotalPrice    DECIMAL(10,2) NOT NULL,     -- итоговая стоимость подноса
    PaymentMethod NVARCHAR(20) NOT NULL,      -- 'Наличные' / 'Карта'
    Date          DATETIME NOT NULL DEFAULT GETDATE(),  -- когда оформили
    CONSTRAINT FK_Order_Seat FOREIGN KEY (SeatId) REFERENCES Seats(Id)
);
GO

-- 6) Наполняем тестовыми данными
--    Блюда: по 2-3 на каждый тип
INSERT INTO Dishes (Name, Type, Price) VALUES
    (N'Борщ',              N'Суп',     120.00),
    (N'Куриный суп',       N'Суп',     100.00),
    (N'Гороховый суп',     N'Суп',      90.00),
    (N'Котлета с пюре',    N'Второе',  180.00),
    (N'Плов',              N'Второе',  160.00),
    (N'Гуляш с гречкой',   N'Второе',  170.00),
    (N'Салат Цезарь',      N'Салат',   140.00),
    (N'Винегрет',          N'Салат',    80.00),
    (N'Овощной салат',     N'Салат',    90.00),
    (N'Компот',            N'Напиток',  40.00),
    (N'Чай',               N'Напиток',  30.00),
    (N'Морс',              N'Напиток',  50.00);

-- Два готовых комбо
INSERT INTO Combos (Name, Price) VALUES
    (N'Бизнес-ланч (суп + второе + напиток)', 300.00),
    (N'Лёгкий обед (салат + напиток)',        150.00);

-- Места: 8 штук, часть занята заранее (IsOccupied=1)
INSERT INTO Seats (Number, IsOccupied) VALUES
    (1, 0), (2, 0), (3, 1), (4, 0),
    (5, 0), (6, 1), (7, 0), (8, 0);
GO

PRINT 'Готово: база CanteenDB создана и заполнена.';
