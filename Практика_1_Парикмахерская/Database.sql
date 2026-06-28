-- =====================================================================
--  ПАРИКМАХЕРСКАЯ — скрипт создания локальной БД для SSMS
--  Это ТЕСТОВАЯ база для дома. На экзамене дадут свою — порядок тот же.
--  Как запустить: открыть SSMS -> New Query -> вставить -> Execute (F5).
-- =====================================================================

-- 1) Создаём базу (если уже есть — удаляем и пересоздаём, чтобы было чисто)
IF DB_ID('HairSalonDB') IS NOT NULL
BEGIN
    ALTER DATABASE HairSalonDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE HairSalonDB;
END
GO
CREATE DATABASE HairSalonDB;
GO
USE HairSalonDB;
GO

-- 2) Таблица причёсок (что можно сделать и сколько стоит)
CREATE TABLE Hairstyles (
    Id        INT IDENTITY(1,1) PRIMARY KEY,  -- автономер
    Name      NVARCHAR(100) NOT NULL,         -- название причёски
    Price     DECIMAL(10,2) NOT NULL          -- цена
);
GO

-- 3) Таблица мастеров
CREATE TABLE Masters (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    FullName  NVARCHAR(100) NOT NULL          -- ФИО мастера
);
GO

-- 4) Таблица записей (кто, к кому, на какую причёску, когда)
--    HairstyleId может быть NULL — запись без выбора причёски (по заданию это разрешено)
CREATE TABLE Appointments (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    MasterId     INT NOT NULL,                -- к какому мастеру
    HairstyleId  INT NULL,                    -- какая причёска (может не быть)
    ClientName   NVARCHAR(100) NOT NULL,      -- имя клиента
    Date         DATE NOT NULL,               -- день записи
    Time         NVARCHAR(5) NOT NULL,        -- время "10:00" (строкой — проще)
    CONSTRAINT FK_Appt_Master    FOREIGN KEY (MasterId)    REFERENCES Masters(Id),
    CONSTRAINT FK_Appt_Hairstyle FOREIGN KEY (HairstyleId) REFERENCES Hairstyles(Id)
);
GO

-- 5) Наполняем тестовыми данными
INSERT INTO Hairstyles (Name, Price) VALUES
    (N'Мужская классика', 800.00),
    (N'Каре',            1500.00),
    (N'Окрашивание',     3000.00),
    (N'Детская стрижка',  500.00);

INSERT INTO Masters (FullName) VALUES
    (N'Иванова Анна'),
    (N'Петров Сергей'),
    (N'Сидорова Мария');
GO

PRINT 'Готово: база HairSalonDB создана и заполнена.';
