-- ==========================================
-- SQL SERVER DATABASE SCHEMA & SEED SCRIPT
-- SYSTEM: PC STORE RETAIL MANAGEMENT SYSTEM
-- ==========================================

-- 1. Create Database (If not exists)
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = N'PcStoreRetailDb')
BEGIN
    CREATE DATABASE PcStoreRetailDb;
END
GO

USE PcStoreRetailDb;
GO

-- 2. Drop existing tables to ensure clean setup (In order of dependency)
IF OBJECT_ID('dbo.CartItems', 'U') IS NOT NULL DROP TABLE dbo.CartItems;
IF OBJECT_ID('dbo.AuditLogs', 'U') IS NOT NULL DROP TABLE dbo.AuditLogs;
IF OBJECT_ID('dbo.WarrantyClaims', 'U') IS NOT NULL DROP TABLE dbo.WarrantyClaims;
IF OBJECT_ID('dbo.Warranties', 'U') IS NOT NULL DROP TABLE dbo.Warranties;
IF OBJECT_ID('dbo.OrderItems', 'U') IS NOT NULL DROP TABLE dbo.OrderItems;
IF OBJECT_ID('dbo.Orders', 'U') IS NOT NULL DROP TABLE dbo.Orders;
IF OBJECT_ID('dbo.ProductSerials', 'U') IS NOT NULL DROP TABLE dbo.ProductSerials;
IF OBJECT_ID('dbo.ProductVariants', 'U') IS NOT NULL DROP TABLE dbo.ProductVariants;
IF OBJECT_ID('dbo.Products', 'U') IS NOT NULL DROP TABLE dbo.Products;
IF OBJECT_ID('dbo.Categories', 'U') IS NOT NULL DROP TABLE dbo.Categories;
IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL DROP TABLE dbo.Users;
GO

-- 3. Create Tables (DDL)

-- Create Users
CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(500) NOT NULL,
    Role NVARCHAR(50) NOT NULL,
    IsDeleted BIT NOT NULL DEFAULT 0,
    DeletedAt DATETIME NULL,
    DeletedBy NVARCHAR(100) NULL
);

-- Create Categories
CREATE TABLE Categories (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    ParentCategoryId INT NULL FOREIGN KEY REFERENCES Categories(Id),
    IsDeleted BIT NOT NULL DEFAULT 0,
    DeletedAt DATETIME NULL,
    DeletedBy NVARCHAR(100) NULL
);

-- Create Products
CREATE TABLE Products (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    BasePrice DECIMAL(18,2) NOT NULL,
    CategoryId INT NOT NULL FOREIGN KEY REFERENCES Categories(Id),
    ImageUrl NVARCHAR(500) NULL,
    IsDeleted BIT NOT NULL DEFAULT 0,
    DeletedAt DATETIME NULL,
    DeletedBy NVARCHAR(100) NULL
);

-- Create ProductVariants
CREATE TABLE ProductVariants (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ProductId INT NOT NULL FOREIGN KEY REFERENCES Products(Id),
    Sku NVARCHAR(100) NOT NULL UNIQUE,
    Name NVARCHAR(200) NOT NULL,
    PriceAdjustment DECIMAL(18,2) NOT NULL DEFAULT 0.00,
    Stock INT NOT NULL DEFAULT 0,
    RowVersion ROWVERSION,
    IsDeleted BIT NOT NULL DEFAULT 0,
    DeletedAt DATETIME NULL,
    DeletedBy NVARCHAR(100) NULL
);

-- Create ProductSerials
CREATE TABLE ProductSerials (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ProductVariantId INT NOT NULL FOREIGN KEY REFERENCES ProductVariants(Id),
    SerialNumber NVARCHAR(100) NOT NULL UNIQUE,
    Status NVARCHAR(50) NOT NULL DEFAULT 'InStock',
    IsDeleted BIT NOT NULL DEFAULT 0,
    DeletedAt DATETIME NULL,
    DeletedBy NVARCHAR(100) NULL
);

-- Create Orders
CREATE TABLE Orders (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL FOREIGN KEY REFERENCES Users(Id),
    OrderDate DATETIME NOT NULL DEFAULT GETDATE(),
    TotalAmount DECIMAL(18,2) NOT NULL,
    Status NVARCHAR(50) NOT NULL DEFAULT 'Pending',
    IsDeleted BIT NOT NULL DEFAULT 0,
    DeletedAt DATETIME NULL,
    DeletedBy NVARCHAR(100) NULL
);

-- Create OrderItems
CREATE TABLE OrderItems (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT NOT NULL FOREIGN KEY REFERENCES Orders(Id),
    ProductVariantId INT NOT NULL FOREIGN KEY REFERENCES ProductVariants(Id),
    AssignedSerial NVARCHAR(100) NULL,
    Price DECIMAL(18,2) NOT NULL,
    IsDeleted BIT NOT NULL DEFAULT 0,
    DeletedAt DATETIME NULL,
    DeletedBy NVARCHAR(100) NULL
);

-- Create Warranties
CREATE TABLE Warranties (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    OrderItemId INT NOT NULL FOREIGN KEY REFERENCES OrderItems(Id),
    SerialNumber NVARCHAR(100) NOT NULL FOREIGN KEY REFERENCES ProductSerials(SerialNumber),
    StartDate DATETIME NOT NULL,
    EndDate DATETIME NOT NULL,
    Status NVARCHAR(50) NOT NULL DEFAULT 'Active',
    IsDeleted BIT NOT NULL DEFAULT 0,
    DeletedAt DATETIME NULL,
    DeletedBy NVARCHAR(100) NULL
);

-- Create WarrantyClaims
CREATE TABLE WarrantyClaims (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    WarrantyId INT NOT NULL FOREIGN KEY REFERENCES Warranties(Id),
    ClaimDate DATETIME NOT NULL DEFAULT GETDATE(),
    Description NVARCHAR(MAX) NOT NULL,
    Status NVARCHAR(50) NOT NULL DEFAULT 'Pending',
    ResolutionNotes NVARCHAR(MAX) NULL,
    IsDeleted BIT NOT NULL DEFAULT 0,
    DeletedAt DATETIME NULL,
    DeletedBy NVARCHAR(100) NULL
);

-- Create AuditLogs
CREATE TABLE AuditLogs (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TableName NVARCHAR(100) NOT NULL,
    Action NVARCHAR(50) NOT NULL,
    KeyValues NVARCHAR(MAX) NOT NULL,
    OldValues NVARCHAR(MAX) NULL,
    NewValues NVARCHAR(MAX) NULL,
    UserEmail NVARCHAR(150) NOT NULL,
    Timestamp DATETIME NOT NULL DEFAULT GETDATE()
);

-- Create CartItems
CREATE TABLE CartItems (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    ProductVariantId INT NOT NULL FOREIGN KEY REFERENCES ProductVariants(Id),
    Quantity INT NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- 4. Create Indexes
CREATE INDEX IX_ProductVariants_ProductId ON ProductVariants(ProductId);
CREATE INDEX IX_ProductSerials_VariantId ON ProductSerials(ProductVariantId);
CREATE UNIQUE INDEX IX_ProductSerials_SerialNumber ON ProductSerials(SerialNumber) WHERE IsDeleted = 0;
CREATE INDEX IX_Orders_UserId ON Orders(UserId);
CREATE INDEX IX_OrderItems_OrderId ON OrderItems(OrderId);
CREATE INDEX IX_Warranties_SerialNumber ON Warranties(SerialNumber);
CREATE INDEX IX_AuditLogs_Timestamp ON AuditLogs(Timestamp);
GO

-- 5. Seed Data (DML)

-- Seed Users
-- Password is 'Admin@123', 'Employee@123', 'Customer@123' respectively (hashed using secure PBKDF2 algorithm)
INSERT INTO Users (Username, Email, PasswordHash, Role) VALUES
(N'admin', N'admin@pcstore.com', N'ZWQZEWCCCM+q7nl8XlGpakwYqizH3CzZOvjE6cL4JnIYrs7Gw9PzNZnll8Mebz2o', N'Administrator'),
(N'nhanvien', N'nhanvien@pcstore.com', N'58KvmiQOzXAaM/G7lYi51oB8L4fIwFJw9sNLlGF4uK/r9evV9hu2af8VkGF8vEIA', N'Employee'),
(N'khachhang', N'khachhang@gmail.com', N'KEaWbEo/AAVzfOi7SL4bKCJzA4nZoqrhKFMZ85QGjF3bG9QM6zw9VJlVXOKHAcHP', N'Customer');

-- Seed Parent Categories
INSERT INTO Categories (Name, ParentCategoryId) VALUES
(N'Linh Kiện Máy Tính', NULL),
(N'Thiết Bị Ngoại Vi', NULL),
(N'Hệ Thống PC', NULL);
GO

-- Seed Sub-Categories (Using IDs from previous inserts)
DECLARE @ComponentsId INT, @PeripheralsId INT, @SystemsId INT;
SELECT @ComponentsId = Id FROM Categories WHERE Name = N'Linh Kiện Máy Tính';
SELECT @PeripheralsId = Id FROM Categories WHERE Name = N'Thiết Bị Ngoại Vi';
SELECT @SystemsId = Id FROM Categories WHERE Name = N'Hệ Thống PC';

INSERT INTO Categories (Name, ParentCategoryId) VALUES
(N'Bộ Vi Xử Lý (CPU)', @ComponentsId),
(N'Card Đồ Họa (GPU)', @ComponentsId),
(N'Bộ Nhớ Trong (RAM)', @ComponentsId),
(N'Màn Màn Hình Máy Tính', @PeripheralsId),
(N'PC Gaming Đồ Họa', @SystemsId);
GO

-- Seed Products
DECLARE @CpusId INT, @GpusId INT, @MonitorsId INT;
SELECT @CpusId = Id FROM Categories WHERE Name = N'Bộ Vi Xử Lý (CPU)';
SELECT @GpusId = Id FROM Categories WHERE Name = N'Card Đồ Họa (GPU)';
SELECT @MonitorsId = Id FROM Categories WHERE Name = N'Màn Màn Hình Máy Tính';

INSERT INTO Products (Name, Description, BasePrice, CategoryId, ImageUrl) VALUES
(N'Intel Core i9-13900K', N'Bộ vi xử lý máy tính để bàn hiệu năng cực cao với 24 nhân (8 P-core + 16 E-core) và xung nhịp tối đa lên tới 5.8 GHz.', 589.00, @CpusId, N'https://images.unsplash.com/photo-1591488320449-011701bb6704?auto=format&fit=crop&w=400&q=80'),
(N'NVIDIA GeForce RTX 4090', N'Card đồ họa GeForce tối thượng. Mang lại bước nhảy vọt khổng lồ về hiệu năng, hiệu quả năng lượng và đồ họa được hỗ trợ bởi AI.', 1599.00, @GpusId, N'https://images.unsplash.com/photo-1591488320449-011701bb6704?auto=format&fit=crop&w=400&q=80'),
(N'ASUS ROG Swift PG279QM', N'Màn hình chơi game Fast IPS 27-inch QHD (2560 x 1440) với tần số quét 240 Hz và thời gian phản hồi 1 ms siêu nhanh.', 699.00, @MonitorsId, N'https://images.unsplash.com/photo-1527443224154-c4a3942d3acf?auto=format&fit=crop&w=400&q=80');
GO

-- Seed ProductVariants (SKUs)
DECLARE @CpuId INT, @GpuId INT, @MonitorId INT;
SELECT @CpuId = Id FROM Products WHERE Name = N'Intel Core i9-13900K';
SELECT @GpuId = Id FROM Products WHERE Name = N'NVIDIA GeForce RTX 4090';
SELECT @MonitorId = Id FROM Products WHERE Name = N'ASUS ROG Swift PG279QM';

INSERT INTO ProductVariants (ProductId, Sku, Name, PriceAdjustment, Stock) VALUES
(@CpuId, N'CPU-INT-I913900K-BOX', N'Phiên Bản Hộp Chính Hãng', 0.00, 5),
(@CpuId, N'CPU-INT-I913900K-OEM', N'Phiên Bản Tray OEM (Không Hộp)', -30.00, 3),
(@GpuId, N'GPU-NV-RTX4090-FE', N'Phiên Bản Founders Edition', 0.00, 3),
(@GpuId, N'GPU-AS-RTX4090-ROG', N'ASUS ROG Strix OC Siêu Khủng', 250.00, 4),
(@MonitorId, N'MON-AS-PG279QM', N'Màu Đen Nhám Tiêu Chuẩn', 0.00, 10);
GO

-- Seed ProductSerials (Active inventory serials)
DECLARE @CpuVar1Id INT, @CpuVar2Id INT, @GpuVar1Id INT, @GpuVar2Id INT, @MonVar1Id INT;
SELECT @CpuVar1Id = Id FROM ProductVariants WHERE Sku = N'CPU-INT-I913900K-BOX';
SELECT @CpuVar2Id = Id FROM ProductVariants WHERE Sku = N'CPU-INT-I913900K-OEM';
SELECT @GpuVar1Id = Id FROM ProductVariants WHERE Sku = N'GPU-NV-RTX4090-FE';
SELECT @GpuVar2Id = Id FROM ProductVariants WHERE Sku = N'GPU-AS-RTX4090-ROG';
SELECT @MonVar1Id = Id FROM ProductVariants WHERE Sku = N'MON-AS-PG279QM';

INSERT INTO ProductSerials (ProductVariantId, SerialNumber, Status) VALUES
(@CpuVar1Id, N'SN-CPU-I9BOX-001', N'InStock'),
(@CpuVar1Id, N'SN-CPU-I9BOX-002', N'InStock'),
(@CpuVar1Id, N'SN-CPU-I9BOX-003', N'InStock'),
(@CpuVar1Id, N'SN-CPU-I9BOX-004', N'InStock'),
(@CpuVar1Id, N'SN-CPU-I9BOX-005', N'InStock'),

(@CpuVar2Id, N'SN-CPU-I9OEM-001', N'InStock'),
(@CpuVar2Id, N'SN-CPU-I9OEM-002', N'InStock'),
(@CpuVar2Id, N'SN-CPU-I9OEM-003', N'InStock'),

(@GpuVar1Id, N'SN-GPU-4090FE-001', N'InStock'),
(@GpuVar1Id, N'SN-GPU-4090FE-002', N'InStock'),
(@GpuVar1Id, N'SN-GPU-4090FE-003', N'InStock'),

(@GpuVar2Id, N'SN-GPU-4090ROG-001', N'InStock'),
(@GpuVar2Id, N'SN-GPU-4090ROG-002', N'InStock'),
(@GpuVar2Id, N'SN-GPU-4090ROG-003', N'InStock'),
(@GpuVar2Id, N'SN-GPU-4090ROG-004', N'InStock'),

(@MonVar1Id, N'SN-MON-ROG270-001', N'InStock'),
(@MonVar1Id, N'SN-MON-ROG270-002', N'InStock'),
(@MonVar1Id, N'SN-MON-ROG270-003', N'InStock'),
(@MonVar1Id, N'SN-MON-ROG270-004', N'InStock'),
(@MonVar1Id, N'SN-MON-ROG270-005', N'InStock');
GO

PRINT 'Database creation and seeding completed successfully!';
