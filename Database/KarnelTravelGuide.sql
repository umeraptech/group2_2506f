-- ============================================================================
-- Karnel Travel Guide (http://www.Karneltravelguide.com)
-- SQL Server Database Creation & Seed Script
-- Compatible with SQL Server 2019 / LocalDB / SQL Server Management Studio
-- ============================================================================

IF DB_ID(N'KarnelTravelGuideDb') IS NULL
BEGIN
    CREATE DATABASE [KarnelTravelGuideDb];
END
GO

USE [KarnelTravelGuideDb];
GO

-- 1. TouristSpots Table
IF OBJECT_ID(N'dbo.TouristSpots', N'U') IS NULL
CREATE TABLE [dbo].[TouristSpots] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name] NVARCHAR(120) NOT NULL,
    [Location] NVARCHAR(120) NOT NULL,
    [Country] NVARCHAR(80) NOT NULL,
    [Category] NVARCHAR(60) NOT NULL,
    [BestSeason] NVARCHAR(80) NOT NULL,
    [EntryFee] DECIMAL(10,2) NOT NULL,
    [QualityStars] INT NOT NULL,
    [GroupCapacity] INT NOT NULL,
    [IsAvailable] BIT NOT NULL,
    [IsFeatured] BIT NOT NULL,
    [Description] NVARCHAR(1000) NOT NULL,
    [Highlights] NVARCHAR(300) NOT NULL,
    [ImageUrl] NVARCHAR(260) NOT NULL
);
GO

-- 2. TravelOptions Table (Transportation Facilities)
IF OBJECT_ID(N'dbo.TravelOptions', N'U') IS NULL
CREATE TABLE [dbo].[TravelOptions] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Title] NVARCHAR(120) NOT NULL,
    [TransportType] NVARCHAR(60) NOT NULL,
    [OriginCity] NVARCHAR(100) NOT NULL,
    [DestinationCity] NVARCHAR(100) NOT NULL,
    [Duration] NVARCHAR(60) NOT NULL,
    [Price] DECIMAL(10,2) NOT NULL,
    [QualityStars] INT NOT NULL,
    [QualityTier] NVARCHAR(50) NOT NULL,
    [SeatQuantity] INT NOT NULL,
    [IsAvailable] BIT NOT NULL,
    [IsNew] BIT NOT NULL,
    [ScheduleInfo] NVARCHAR(150) NOT NULL,
    [Description] NVARCHAR(1000) NOT NULL,
    [ImageUrl] NVARCHAR(260) NOT NULL
);
GO

-- 3. Hotels Table
IF OBJECT_ID(N'dbo.Hotels', N'U') IS NULL
CREATE TABLE [dbo].[Hotels] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name] NVARCHAR(120) NOT NULL,
    [Location] NVARCHAR(120) NOT NULL,
    [Country] NVARCHAR(80) NOT NULL,
    [PricePerNight] DECIMAL(10,2) NOT NULL,
    [QualityStars] INT NOT NULL,
    [QualityLabel] NVARCHAR(60) NOT NULL,
    [RoomQuantity] INT NOT NULL,
    [IsAvailable] BIT NOT NULL,
    [IsNew] BIT NOT NULL,
    [DiscountPercent] INT NOT NULL,
    [Amenities] NVARCHAR(250) NOT NULL,
    [Description] NVARCHAR(1000) NOT NULL,
    [ImageUrl] NVARCHAR(260) NOT NULL
);
GO

-- 4. Restaurants Table
IF OBJECT_ID(N'dbo.Restaurants', N'U') IS NULL
CREATE TABLE [dbo].[Restaurants] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name] NVARCHAR(120) NOT NULL,
    [Location] NVARCHAR(120) NOT NULL,
    [Country] NVARCHAR(80) NOT NULL,
    [Cuisine] NVARCHAR(80) NOT NULL,
    [AveragePrice] DECIMAL(10,2) NOT NULL,
    [QualityStars] INT NOT NULL,
    [QualityLabel] NVARCHAR(60) NOT NULL,
    [SeatingQuantity] INT NOT NULL,
    [IsAvailable] BIT NOT NULL,
    [IsNew] BIT NOT NULL,
    [DiscountPercent] INT NOT NULL,
    [SignatureDishes] NVARCHAR(250) NOT NULL,
    [Description] NVARCHAR(1000) NOT NULL,
    [ImageUrl] NVARCHAR(260) NOT NULL
);
GO

-- 5. Resorts Table
IF OBJECT_ID(N'dbo.Resorts', N'U') IS NULL
CREATE TABLE [dbo].[Resorts] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name] NVARCHAR(120) NOT NULL,
    [Location] NVARCHAR(120) NOT NULL,
    [Country] NVARCHAR(80) NOT NULL,
    [ResortType] NVARCHAR(80) NOT NULL,
    [PricePerNight] DECIMAL(10,2) NOT NULL,
    [QualityStars] INT NOT NULL,
    [QualityLabel] NVARCHAR(60) NOT NULL,
    [VillaQuantity] INT NOT NULL,
    [IsAvailable] BIT NOT NULL,
    [IsNew] BIT NOT NULL,
    [DiscountPercent] INT NOT NULL,
    [Facilities] NVARCHAR(250) NOT NULL,
    [Description] NVARCHAR(1000) NOT NULL,
    [ImageUrl] NVARCHAR(260) NOT NULL
);
GO

-- 6. TravelPackages Table
IF OBJECT_ID(N'dbo.TravelPackages', N'U') IS NULL
CREATE TABLE [dbo].[TravelPackages] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Title] NVARCHAR(140) NOT NULL,
    [Destination] NVARCHAR(120) NOT NULL,
    [DurationDays] INT NOT NULL,
    [IncludesSummary] NVARCHAR(250) NOT NULL,
    [OriginalPrice] DECIMAL(10,2) NOT NULL,
    [DiscountedPrice] DECIMAL(10,2) NOT NULL,
    [DiscountPercent] INT NOT NULL,
    [AvailableSlots] INT NOT NULL,
    [IsAvailable] BIT NOT NULL,
    [IsNew] BIT NOT NULL,
    [Description] NVARCHAR(1000) NOT NULL,
    [ImageUrl] NVARCHAR(260) NOT NULL
);
GO

-- 7. BookingOrders Table
IF OBJECT_ID(N'dbo.BookingOrders', N'U') IS NULL
CREATE TABLE [dbo].[BookingOrders] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [OrderReference] NVARCHAR(30) NOT NULL UNIQUE,
    [CustomerName] NVARCHAR(100) NOT NULL,
    [CustomerEmail] NVARCHAR(120) NOT NULL,
    [CustomerPhone] NVARCHAR(30) NOT NULL,
    [OrderCategory] NVARCHAR(60) NOT NULL,
    [ItemName] NVARCHAR(160) NOT NULL,
    [TravelDate] DATETIME2 NOT NULL,
    [Quantity] INT NOT NULL,
    [EstimatedTotal] DECIMAL(10,2) NOT NULL,
    [SpecialRequests] NVARCHAR(800) NULL,
    [Status] NVARCHAR(30) NOT NULL,
    [CreatedAt] DATETIME2 NOT NULL
);
GO

-- 8. CustomerFeedbacks Table
IF OBJECT_ID(N'dbo.CustomerFeedbacks', N'U') IS NULL
CREATE TABLE [dbo].[CustomerFeedbacks] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [VisitorName] NVARCHAR(100) NOT NULL,
    [Email] NVARCHAR(120) NOT NULL,
    [Rating] INT NOT NULL,
    [Category] NVARCHAR(60) NOT NULL,
    [Comments] NVARCHAR(1000) NOT NULL,
    [SubmittedAt] DATETIME2 NOT NULL
);
GO

-- 9. AdminUsers Table
IF OBJECT_ID(N'dbo.AdminUsers', N'U') IS NULL
CREATE TABLE [dbo].[AdminUsers] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Username] NVARCHAR(60) NOT NULL UNIQUE,
    [PasswordHash] NVARCHAR(128) NOT NULL,
    [FullName] NVARCHAR(100) NOT NULL,
    [Role] NVARCHAR(40) NOT NULL
);
GO

-- Note: Seed data is inserted automatically by Data/DbInitializer.cs on application startup,
-- or restored directly from Database/KarnelTravelGuide.bak via:
-- RESTORE DATABASE [KarnelTravelGuideDb] FROM DISK = N'<path>\Database\KarnelTravelGuide.bak' WITH REPLACE;
