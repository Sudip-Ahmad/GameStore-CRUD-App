-- Video Game Shop Management System - Database Setup Script
-- Run in SSMS / LocalDB against the database used by the app's connection string
-- (see App.config: Initial Catalog=dbVideoGameShop)

IF OBJECT_ID('dbo.Games', 'U') IS NOT NULL DROP TABLE dbo.Games;
IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL DROP TABLE dbo.Users;

CREATE TABLE dbo.Users
(
    UserId      INT IDENTITY(1,1) PRIMARY KEY,
    Username    NVARCHAR(50)  NOT NULL UNIQUE,
    Password    NVARCHAR(256) NOT NULL,
    Role        NVARCHAR(20)  NOT NULL DEFAULT 'Staff'
);

CREATE TABLE dbo.Games
(
    GameId          INT IDENTITY(1,1) PRIMARY KEY,
    Title           NVARCHAR(150) NOT NULL,
    Genre           NVARCHAR(50)  NOT NULL,
    Platform        NVARCHAR(50)  NOT NULL,
    Price           DECIMAL(10,2) NOT NULL,
    StockQuantity   INT           NOT NULL,
    ReleaseYear     INT           NOT NULL
);

-- Sample seed data
INSERT INTO dbo.Games (Title, Genre, Platform, Price, StockQuantity, ReleaseYear) VALUES
('The Legend of Zelda: Tears of the Kingdom', 'Action-Adventure', 'Nintendo Switch', 59.99, 25, 2023),
('God of War Ragnarok', 'Action', 'PlayStation 5', 49.99, 15, 2022),
('Halo Infinite', 'FPS', 'Xbox Series X', 39.99, 10, 2021),
('Elden Ring', 'RPG', 'PC', 59.99, 30, 2022);
