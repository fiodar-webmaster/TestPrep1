CREATE DATABASE GenshinAdoNet;
GO

USE GenshinAdoNet;
GO

-- 1. Create Tables
CREATE TABLE dbo.WeaponTypes (
                                 IdWeaponType INT IDENTITY(1,1) PRIMARY KEY,
                                 Name NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE dbo.Weapons (
                             IdWeapon INT IDENTITY(1,1) PRIMARY KEY,
                             IdWeaponType INT NOT NULL FOREIGN KEY REFERENCES dbo.WeaponTypes(IdWeaponType),
                             Name NVARCHAR(100) NOT NULL,
                             BaseAtk INT NOT NULL,
                             IsActive BIT NOT NULL DEFAULT 1
);

CREATE TABLE dbo.Players (
                             IdPlayer INT IDENTITY(1,1) PRIMARY KEY,
                             Username NVARCHAR(80) NOT NULL UNIQUE,
                             Email NVARCHAR(120) NOT NULL UNIQUE,
                             UID NVARCHAR(20) NOT NULL UNIQUE,
                             IsActive BIT NOT NULL DEFAULT 1
);

CREATE TABLE dbo.Characters (
                                IdCharacter INT IDENTITY(1,1) PRIMARY KEY,
                                IdPlayer INT NOT NULL FOREIGN KEY REFERENCES dbo.Players(IdPlayer),
                                IdWeapon INT NOT NULL FOREIGN KEY REFERENCES dbo.Weapons(IdWeapon),
                                Name NVARCHAR(100) NOT NULL,
                                AcquiredDate DATETIME2(0) NOT NULL,
                                Status NVARCHAR(30) NOT NULL, -- 'Leveling', 'Built', 'Benched'
                                BuildNotes NVARCHAR(500) NULL,
                                CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME()
);
GO

-- 2. Seed Data
INSERT INTO dbo.WeaponTypes (Name) VALUES ('Sword'), ('Polearm'), ('Bow'), ('Catalyst'), ('Claymore');

INSERT INTO dbo.Weapons (IdWeaponType, Name, BaseAtk, IsActive) VALUES
                                                                    (2, 'Staff of Homa', 608, 1),
                                                                    (2, 'Black Tassel', 354, 1),
                                                                    (1, 'Mistsplitter Reforged', 674, 1);

INSERT INTO dbo.Players (Username, Email, UID, IsActive) VALUES
                                                             ('Traveler99', 'traveler@teyvat.com', '700123456', 1),
                                                             ('WhaleLord', 'whale@teyvat.com', '700999999', 1);

INSERT INTO dbo.Characters (IdPlayer, IdWeapon, Name, AcquiredDate, Status, BuildNotes) VALUES
                                                                                            (1, 2, 'Zhongli', '2023-09-05T14:00:00', 'Built', 'Full HP shield bot.'),
                                                                                            (1, 1, 'Hu Tao', '2023-10-12T18:30:00', 'Leveling', 'Needs more Crimson Witch artifacts.'),
                                                                                            (2, 3, 'Ayaka', '2024-01-01T12:00:00', 'Built', 'Perfect Blizzard Strayer set.');
GO