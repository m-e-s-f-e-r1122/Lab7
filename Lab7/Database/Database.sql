-- =====================================================================
--  Database script for Labs 5, 6 and 7   (SQL Server / SQL Express)
--  Run this ONCE in SSMS or in Visual Studio (SQL Server Object Explorer)
-- =====================================================================
IF DB_ID('LabsDB') IS NULL
    CREATE DATABASE LabsDB;
GO
USE LabsDB;
GO

DROP TABLE IF EXISTS [dbo].[orderline];
DROP TABLE IF EXISTS [dbo].[bookorder];
DROP TABLE IF EXISTS [dbo].[myorders];
DROP TABLE IF EXISTS [dbo].[usersaccounts];
DROP TABLE IF EXISTS [dbo].[items];
DROP TABLE IF EXISTS [dbo].[book];
DROP TABLE IF EXISTS [dbo].[categories];
GO

-- ---------- Lab 4 / 5 : categories + book ----------
CREATE TABLE [dbo].[categories] (
    [Id]       INT IDENTITY (1, 1) NOT NULL,
    [category] VARCHAR (50) NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

CREATE TABLE [dbo].[book] (
    [Id]           INT IDENTITY (1, 1) NOT NULL,
    [title]        VARCHAR (100) NULL,
    [info]         VARCHAR (200) NULL,
    [price]        INT NULL,
    [discount]     VARCHAR (10) NULL,
    [pubdate]      DATE NULL,
    [category]     INT NULL,
    [bookquantity] INT NULL,
    [imgfile]      VARCHAR (100) NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

-- ---------- Lab 5 - Part 2 : usersaccounts + myorders ----------
CREATE TABLE [dbo].[usersaccounts] (
    [Id]   INT IDENTITY (1, 1) NOT NULL,
    [name] VARCHAR (50) NULL,
    [pass] VARCHAR (50) NULL,
    [role] VARCHAR (50) NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

CREATE TABLE [dbo].[myorders] (
    [Id]       INT IDENTITY (1, 1) NOT NULL,
    [custid]   INT NULL,
    [bookid]   INT NULL,
    [buydate]  DATE DEFAULT (getdate()) NULL,
    [quantity] INT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

-- ---------- Lab 6 : bookorder + orderline ----------
CREATE TABLE [dbo].[bookorder] (
    [Id]        INT IDENTITY (1, 1) NOT NULL,
    [custname]  VARCHAR (50) NOT NULL,
    [orderdate] DATE DEFAULT (getdate()) NOT NULL,
    [total]     INT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

CREATE TABLE [dbo].[orderline] (
    [Id]        INT IDENTITY (1, 1) NOT NULL,
    [orderid]   INT NOT NULL,
    [itemname]  VARCHAR (100) NULL,
    [itemquant] INT NULL,
    [itemprice] DECIMAL (10, 2) NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

-- ---------- Lab 7 : items ----------
CREATE TABLE [dbo].[items] (
    [Id]          INT IDENTITY (1, 1) NOT NULL,
    [title]       VARCHAR (100) NULL,
    [description] VARCHAR (200) NULL,
    [price]       INT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

-- =====================  SAMPLE DATA  =====================
INSERT INTO categories (category) VALUES ('CS'), ('IS'), ('CE');

INSERT INTO book (title, info, price, discount, pubdate, category, bookquantity, imgfile) VALUES
('book1', 'Keyboard and computer basics', 50,  'no',  '2025-09-30', 1, 30, 'book1.jpg'),
('book2', 'Computer fundamentals',        150, 'yes', '2025-09-11', 2, 40, 'book2.jpg'),
('book3', 'Computer parts guide',         250, 'no',  '2025-10-01', 1, 50, 'book3.jpg');

INSERT INTO usersaccounts (name, pass, role) VALUES
('aiman', '4111', 'customer'),
('ali',   '2222', 'customer'),
('emad',  '3333', 'admin');

INSERT INTO myorders (custid, bookid, buydate, quantity) VALUES
(1, 1, '2025-08-22', 3),
(1, 2, '2025-10-06', 2),
(2, 3, '2025-10-06', 4);

INSERT INTO items (title, description, price) VALUES
('Coffee', 'drinks', 80);
GO
