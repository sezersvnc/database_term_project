-- =============================================
-- Car Rental Database Project
-- 02 - Tables
-- =============================================

USE RentalCarDB;
GO

-- vehicle categories (Economy, SUV, Luxury ...)
CREATE TABLE Categories (
    CategoryID   INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(50) NOT NULL,
    DailyPrice   DECIMAL(10,2) NOT NULL,
    CONSTRAINT UQ_Categories_Name UNIQUE (CategoryName),
    CONSTRAINT CK_Categories_DailyPrice CHECK (DailyPrice > 0)
);
GO

-- cars of the company
CREATE TABLE Vehicles (
    VehicleID  INT IDENTITY(1,1) PRIMARY KEY,
    CategoryID INT NOT NULL,
    PlateNo    NVARCHAR(15) NOT NULL,
    Brand      NVARCHAR(50) NOT NULL,
    Model      NVARCHAR(50) NOT NULL,
    ModelYear  INT NOT NULL,
    Color      NVARCHAR(20) NULL,
    Km         INT NOT NULL CONSTRAINT DF_Vehicles_Km DEFAULT 0,
    Status     NVARCHAR(20) NOT NULL CONSTRAINT DF_Vehicles_Status DEFAULT 'Available',
    CONSTRAINT UQ_Vehicles_PlateNo UNIQUE (PlateNo),
    CONSTRAINT CK_Vehicles_ModelYear CHECK (ModelYear BETWEEN 1990 AND 2030),
    CONSTRAINT CK_Vehicles_Km CHECK (Km >= 0),
    CONSTRAINT CK_Vehicles_Status CHECK (Status IN ('Available', 'Rented', 'Maintenance')),
    CONSTRAINT FK_Vehicles_Categories FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID)
);
GO

CREATE TABLE Customers (
    CustomerID  INT IDENTITY(1,1) PRIMARY KEY,
    FirstName   NVARCHAR(50) NOT NULL,
    LastName    NVARCHAR(50) NOT NULL,
    TCNo        CHAR(11) NOT NULL,
    Phone       NVARCHAR(15) NOT NULL,
    Email       NVARCHAR(100) NULL,
    LicenseNo   NVARCHAR(20) NOT NULL,
    CreatedDate DATETIME NOT NULL CONSTRAINT DF_Customers_CreatedDate DEFAULT GETDATE(),
    CONSTRAINT UQ_Customers_TCNo UNIQUE (TCNo),
    CONSTRAINT CK_Customers_TCNo CHECK (LEN(TCNo) = 11)
);
GO

CREATE TABLE Employees (
    EmployeeID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName  NVARCHAR(50) NOT NULL,
    LastName   NVARCHAR(50) NOT NULL,
    Phone      NVARCHAR(15) NULL,
    HireDate   DATE NOT NULL CONSTRAINT DF_Employees_HireDate DEFAULT GETDATE()
);
GO

-- rental records
-- ReturnDate is NULL while the car is still with the customer
-- TotalPrice is calculated by the trigger trg_RentalInsert
CREATE TABLE Rentals (
    RentalID   INT IDENTITY(1,1) PRIMARY KEY,
    VehicleID  INT NOT NULL,
    CustomerID INT NOT NULL,
    EmployeeID INT NOT NULL,
    StartDate  DATE NOT NULL,
    EndDate    DATE NOT NULL,
    ReturnDate DATE NULL,
    TotalPrice DECIMAL(10,2) NULL,
    -- rental period must be at least 1 day
    CONSTRAINT CK_Rentals_Dates CHECK (EndDate > StartDate),
    CONSTRAINT CK_Rentals_ReturnDate CHECK (ReturnDate IS NULL OR ReturnDate >= StartDate),
    CONSTRAINT FK_Rentals_Vehicles FOREIGN KEY (VehicleID) REFERENCES Vehicles(VehicleID),
    CONSTRAINT FK_Rentals_Customers FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID),
    CONSTRAINT FK_Rentals_Employees FOREIGN KEY (EmployeeID) REFERENCES Employees(EmployeeID)
);
GO

CREATE TABLE Payments (
    PaymentID   INT IDENTITY(1,1) PRIMARY KEY,
    RentalID    INT NOT NULL,
    Amount      DECIMAL(10,2) NOT NULL,
    PaymentDate DATETIME NOT NULL CONSTRAINT DF_Payments_PaymentDate DEFAULT GETDATE(),
    PaymentType NVARCHAR(20) NOT NULL CONSTRAINT DF_Payments_PaymentType DEFAULT 'Cash',
    CONSTRAINT CK_Payments_Amount CHECK (Amount > 0),
    CONSTRAINT CK_Payments_PaymentType CHECK (PaymentType IN ('Cash', 'Credit Card')),
    CONSTRAINT FK_Payments_Rentals FOREIGN KEY (RentalID) REFERENCES Rentals(RentalID)
);
GO

-- users of the web application
-- Can... columns are the permissions, admin has all of them
CREATE TABLE Users (
    UserID    INT IDENTITY(1,1) PRIMARY KEY,
    UserName  NVARCHAR(50) NOT NULL,
    Password  NVARCHAR(100) NOT NULL,
    CanRead   BIT NOT NULL CONSTRAINT DF_Users_CanRead DEFAULT 1,
    CanInsert BIT NOT NULL CONSTRAINT DF_Users_CanInsert DEFAULT 0,
    CanUpdate BIT NOT NULL CONSTRAINT DF_Users_CanUpdate DEFAULT 0,
    CanDelete BIT NOT NULL CONSTRAINT DF_Users_CanDelete DEFAULT 0,
    CONSTRAINT UQ_Users_UserName UNIQUE (UserName)
);
GO

-- archive tables for deleted records ("Deleted X Records")
CREATE TABLE DeletedCustomerRecords (
    DeletedID   INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID  INT NOT NULL,
    FirstName   NVARCHAR(50),
    LastName    NVARCHAR(50),
    TCNo        CHAR(11),
    Phone       NVARCHAR(15),
    DeletedDate DATETIME NOT NULL CONSTRAINT DF_DeletedCustomer_Date DEFAULT GETDATE(),
    DeletedBy   NVARCHAR(50) NULL
);
GO

CREATE TABLE DeletedVehicleRecords (
    DeletedID   INT IDENTITY(1,1) PRIMARY KEY,
    VehicleID   INT NOT NULL,
    PlateNo     NVARCHAR(15),
    Brand       NVARCHAR(50),
    Model       NVARCHAR(50),
    ModelYear   INT,
    DeletedDate DATETIME NOT NULL CONSTRAINT DF_DeletedVehicle_Date DEFAULT GETDATE(),
    DeletedBy   NVARCHAR(50) NULL
);
GO

CREATE TABLE DeletedRentalRecords (
    DeletedID   INT IDENTITY(1,1) PRIMARY KEY,
    RentalID    INT NOT NULL,
    CustomerID  INT,
    VehicleID   INT,
    StartDate   DATE,
    EndDate     DATE,
    TotalPrice  DECIMAL(10,2),
    DeletedDate DATETIME NOT NULL CONSTRAINT DF_DeletedRental_Date DEFAULT GETDATE(),
    DeletedBy   NVARCHAR(50) NULL
);
GO
