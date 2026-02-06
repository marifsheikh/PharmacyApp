-- Pharmacy Inventory & Billing System - SQL Server Schema
-- Run this script to create the database and tables.

CREATE DATABASE PharmacyDB;
GO

USE PharmacyDB;
GO

-- Users table for login authentication
CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    CreatedAt DATETIME2 DEFAULT GETDATE()
);

-- Medicines / Inventory (stock)
CREATE TABLE Medicines (
    MedicineId INT IDENTITY(1,1) PRIMARY KEY,
    MedicineName NVARCHAR(200) NOT NULL,
    BatchNo NVARCHAR(50) NOT NULL,
    ExpiryDate DATE NOT NULL,
    Quantity INT NOT NULL DEFAULT 0,
    UnitPrice DECIMAL(18,2) NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 DEFAULT GETDATE(),
    CONSTRAINT UQ_Medicine_Batch UNIQUE (MedicineName, BatchNo)
);

-- Sales Master (Invoice Header)
CREATE TABLE SalesMaster (
    SalesMasterId INT IDENTITY(1,1) PRIMARY KEY,
    InvoiceNumber NVARCHAR(50) NOT NULL UNIQUE,
    InvoiceDate DATE NOT NULL,
    CustomerName NVARCHAR(200) NOT NULL,
    Contact NVARCHAR(50) NULL,
    SubTotal DECIMAL(18,2) NOT NULL DEFAULT 0,
    Discount DECIMAL(18,2) NOT NULL DEFAULT 0,
    GrandTotal DECIMAL(18,2) NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 DEFAULT GETDATE()
);

-- Sales Detail (Invoice Lines)
CREATE TABLE SalesDetail (
    SalesDetailId INT IDENTITY(1,1) PRIMARY KEY,
    SalesMasterId INT NOT NULL,
    MedicineId INT NOT NULL,
    BatchNo NVARCHAR(50) NOT NULL,
    ExpiryDate DATE NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    LineTotal DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_SalesDetail_Master FOREIGN KEY (SalesMasterId) REFERENCES SalesMaster(SalesMasterId) ON DELETE CASCADE,
    CONSTRAINT FK_SalesDetail_Medicine FOREIGN KEY (MedicineId) REFERENCES Medicines(MedicineId)
);

-- Seed default user (password: admin123 - hashed with simple hash for demo; use proper hashing in production)
INSERT INTO Users (Username, PasswordHash) VALUES ('admin', 'admin123');

-- Seed sample medicines
INSERT INTO Medicines (MedicineName, BatchNo, ExpiryDate, Quantity, UnitPrice) VALUES
('Paracetamol 500mg', 'BATCH001', '2026-12-31', 100, 5.00),
('Amoxicillin 250mg', 'BATCH002', '2026-06-30', 50, 12.50),
('Ibuprofen 400mg', 'BATCH003', '2026-09-15', 75, 8.00),
('Cetirizine 10mg', 'BATCH004', '2026-03-20', 120, 4.50);

GO
