/* =====================================================
   ERP SYSTEM - FULL DATABASE SETUP + DEMO DATA
   SQL SERVER SCRIPT (READY TO RUN)
===================================================== */

-- =========================================
-- 1. CREATE DATABASE
-- =========================================
CREATE DATABASE ERP_DB;
GO

USE ERP_DB;
GO

-- =========================================
-- 2. USERS & ROLES
-- =========================================

CREATE TABLE Users (
    UserId INT IDENTITY PRIMARY KEY,
    Username NVARCHAR(100) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    Email NVARCHAR(150),
    IsActive BIT DEFAULT 1,
    CreatedDate DATETIME DEFAULT GETDATE()
);

CREATE TABLE Roles (
    RoleId INT IDENTITY PRIMARY KEY,
    RoleName NVARCHAR(100) NOT NULL,
    IsSystem BIT DEFAULT 0
);

CREATE TABLE UserRoles (
    Id INT IDENTITY PRIMARY KEY,
    UserId INT,
    RoleId INT,
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (RoleId) REFERENCES Roles(RoleId)
);

-- =========================================
-- 3. MODULE SYSTEM
-- =========================================

CREATE TABLE Modules (
    ModuleId INT IDENTITY PRIMARY KEY,
    ModuleName NVARCHAR(100),
    ModuleCode NVARCHAR(50),
    Icon NVARCHAR(50),
    SortOrder INT,
    IsActive BIT DEFAULT 1,
    CreatedDate DATETIME DEFAULT GETDATE()
);

CREATE TABLE ModuleFeatures (
    FeatureId INT IDENTITY PRIMARY KEY,
    ModuleId INT,
    FeatureName NVARCHAR(100),
    FeatureCode NVARCHAR(50),
    Url NVARCHAR(200),
    FOREIGN KEY (ModuleId) REFERENCES Modules(ModuleId)
);

-- =========================================
-- 4. ACTIONS (PERMISSION TYPES)
-- =========================================

CREATE TABLE Actions (
    ActionId INT IDENTITY PRIMARY KEY,
    ActionName NVARCHAR(50)
);

-- =========================================
-- 5. ROLE PERMISSIONS
-- =========================================

CREATE TABLE RolePermissions (
    RolePermissionId INT IDENTITY PRIMARY KEY,
    RoleId INT,
    FeatureId INT,
    ActionId INT,
    IsAllowed BIT DEFAULT 0,

    FOREIGN KEY (RoleId) REFERENCES Roles(RoleId),
    FOREIGN KEY (FeatureId) REFERENCES ModuleFeatures(FeatureId),
    FOREIGN KEY (ActionId) REFERENCES Actions(ActionId)
);

-- =========================================
-- 6. MENU SYSTEM
-- =========================================

CREATE TABLE Menus (
    MenuId INT IDENTITY PRIMARY KEY,
    ModuleId INT,
    ParentMenuId INT NULL,
    MenuName NVARCHAR(100),
    Url NVARCHAR(200),
    Icon NVARCHAR(50),
    SortOrder INT,

    FOREIGN KEY (ModuleId) REFERENCES Modules(ModuleId)
);

-- =========================================
-- 7. BILLING MODULE
-- =========================================

CREATE TABLE Customers (
    CustomerId INT IDENTITY PRIMARY KEY,
    CustomerName NVARCHAR(200),
    Phone NVARCHAR(50),
    Email NVARCHAR(150),

    CreatedBy INT,
    CreatedDate DATETIME DEFAULT GETDATE(),
    ModifiedBy INT NULL,
    ModifiedDate DATETIME NULL,
    IsDeleted BIT DEFAULT 0
);

CREATE TABLE Invoices (
    InvoiceId INT IDENTITY PRIMARY KEY,
    InvoiceNumber NVARCHAR(50),
    CustomerId INT,
    InvoiceDate DATETIME,
    TotalAmount DECIMAL(18,2),

    CreatedBy INT,
    CreatedDate DATETIME DEFAULT GETDATE(),
    ModifiedBy INT NULL,
    ModifiedDate DATETIME NULL,
    IsDeleted BIT DEFAULT 0,

    FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId)
);

CREATE TABLE InvoiceItems (
    ItemId INT IDENTITY PRIMARY KEY,
    InvoiceId INT,
    ProductName NVARCHAR(200),
    Quantity INT,
    Price DECIMAL(18,2),
    Amount DECIMAL(18,2),

    FOREIGN KEY (InvoiceId) REFERENCES Invoices(InvoiceId)
);

-- =========================================
-- 8. AUDIT LOGS
-- =========================================

CREATE TABLE AuditLogs (
    AuditId INT IDENTITY PRIMARY KEY,
    TableName NVARCHAR(100),
    RecordId INT,
    Action NVARCHAR(50),
    OldData NVARCHAR(MAX),
    NewData NVARCHAR(MAX),
    ChangedBy INT,
    ChangedDate DATETIME DEFAULT GETDATE()
);

-- =========================================
-- 9. DEMO DATA
-- =========================================

-- USERS
INSERT INTO Users (Username, PasswordHash, Email, IsActive)
VALUES 
('admin', 'hashed_password', 'admin@erp.com', 1),
('manager', 'hashed_password', 'manager@erp.com', 1),
('user1', 'hashed_password', 'user1@erp.com', 1);

-- ROLES
INSERT INTO Roles (RoleName, IsSystem)
VALUES 
('Admin', 1),
('Manager', 0),
('User', 0);

-- USER ROLES
INSERT INTO UserRoles (UserId, RoleId)
VALUES 
(1, 1),
(2, 2),
(3, 3);

-- MODULES
INSERT INTO Modules (ModuleName, ModuleCode, Icon, SortOrder, IsActive)
VALUES 
('Billing', 'BILLING', 'fa-file-invoice', 1, 1),
('Inventory', 'INVENTORY', 'fa-boxes', 2, 1),
('HR', 'HR', 'fa-users', 3, 1);

-- FEATURES
INSERT INTO ModuleFeatures (ModuleId, FeatureName, FeatureCode, Url)
VALUES 
(1, 'Invoices', 'INVOICE', '/Invoice/Index'),
(1, 'Customers', 'CUSTOMER', '/Customer/Index'),
(2, 'Products', 'PRODUCT', '/Product/Index'),
(3, 'Employees', 'EMPLOYEE', '/Employee/Index');

-- ACTIONS
INSERT INTO Actions (ActionName)
VALUES ('View'), ('Add'), ('Edit'), ('Delete'), ('Approve');

-- FULL ADMIN ACCESS
INSERT INTO RolePermissions (RoleId, FeatureId, ActionId, IsAllowed)
SELECT 1, FeatureId, ActionId, 1 FROM ModuleFeatures, Actions;

-- CUSTOMERS
INSERT INTO Customers (CustomerName, Phone, Email, CreatedBy)
VALUES 
('ABC Trading LLC', '0501234567', 'abc@trade.com', 1),
('XYZ Supplies', '0507654321', 'xyz@supplies.com', 1);

-- INVOICES
INSERT INTO Invoices (InvoiceNumber, CustomerId, InvoiceDate, TotalAmount, CreatedBy)
VALUES 
('INV-1001', 1, GETDATE(), 1500, 1),
('INV-1002', 2, GETDATE(), 2750, 1);

-- INVOICE ITEMS
INSERT INTO InvoiceItems (InvoiceId, ProductName, Quantity, Price, Amount)
VALUES 
(1, 'Laptop Dell', 1, 1500, 1500),
(2, 'Office Chair', 5, 550, 2750);

-- MENU
INSERT INTO Menus (ModuleId, ParentMenuId, MenuName, Url, Icon, SortOrder)
VALUES 
(1, NULL, 'Billing', NULL, 'fa-file-invoice', 1),
(1, 1, 'Invoices', '/Invoice/Index', 'fa-file', 1),
(1, 1, 'Customers', '/Customer/Index', 'fa-users', 2),
(2, NULL, 'Inventory', NULL, 'fa-boxes', 2),
(2, 4, 'Products', '/Product/Index', 'fa-box', 1),
(3, NULL, 'HR', NULL, 'fa-users', 3),
(3, 6, 'Employees', '/Employee/Index', 'fa-id-card', 1);