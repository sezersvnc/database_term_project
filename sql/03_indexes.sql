-- =============================================
-- Car Rental Database Project
-- 03 - Indexes
-- (primary keys and unique constraints already create their own indexes)
-- =============================================

USE RentalCarDB;
GO

-- foreign key columns, used in joins
CREATE NONCLUSTERED INDEX IX_Vehicles_CategoryID ON Vehicles(CategoryID);
CREATE NONCLUSTERED INDEX IX_Rentals_VehicleID ON Rentals(VehicleID);
CREATE NONCLUSTERED INDEX IX_Rentals_CustomerID ON Rentals(CustomerID);
CREATE NONCLUSTERED INDEX IX_Rentals_EmployeeID ON Rentals(EmployeeID);
CREATE NONCLUSTERED INDEX IX_Payments_RentalID ON Payments(RentalID);
GO

-- for the "available vehicles" report
CREATE NONCLUSTERED INDEX IX_Vehicles_Status ON Vehicles(Status);

-- for searching customers by name (sp_SearchCustomer)
CREATE NONCLUSTERED INDEX IX_Customers_Name ON Customers(LastName, FirstName);

-- for the monthly income report
CREATE NONCLUSTERED INDEX IX_Payments_PaymentDate ON Payments(PaymentDate);

-- for listing rentals by date
CREATE NONCLUSTERED INDEX IX_Rentals_StartDate ON Rentals(StartDate);
GO
