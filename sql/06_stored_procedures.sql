-- =============================================
-- Car Rental Database Project
-- 06 - Stored Procedures
-- =============================================

USE RentalCarDB;
GO

-- Report 1: search customers by first name, last name or both
-- empty parameters are ignored
-- example: EXEC sp_SearchCustomer @FirstName = 'Ahmet', @LastName = NULL
CREATE PROCEDURE sp_SearchCustomer
    @FirstName NVARCHAR(50) = NULL,
    @LastName  NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT c.CustomerID, c.FirstName, c.LastName, c.TCNo, c.Phone, c.Email,
           COUNT(r.RentalID) AS RentalCount,
           ISNULL(SUM(r.TotalPrice), 0) AS TotalSpent
    FROM Customers c
    LEFT JOIN Rentals r ON r.CustomerID = c.CustomerID
    WHERE (@FirstName IS NULL OR @FirstName = '' OR c.FirstName LIKE @FirstName + '%')
      AND (@LastName IS NULL OR @LastName = '' OR c.LastName LIKE @LastName + '%')
    GROUP BY c.CustomerID, c.FirstName, c.LastName, c.TCNo, c.Phone, c.Email
    ORDER BY c.FirstName, c.LastName;
END
GO

-- Report 2: rental history of a car by plate number (part of the plate is enough)
-- example: EXEC sp_RentalsByPlate @PlateNo = '34'
CREATE PROCEDURE sp_RentalsByPlate
    @PlateNo NVARCHAR(15)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT v.PlateNo, v.Brand, v.Model,
           c.FirstName + ' ' + c.LastName AS CustomerName,
           e.FirstName + ' ' + e.LastName AS EmployeeName,
           r.StartDate, r.EndDate, r.ReturnDate, r.TotalPrice
    FROM Rentals r
    INNER JOIN Vehicles v ON v.VehicleID = r.VehicleID
    INNER JOIN Customers c ON c.CustomerID = r.CustomerID
    INNER JOIN Employees e ON e.EmployeeID = r.EmployeeID
    WHERE v.PlateNo LIKE '%' + @PlateNo + '%'
    ORDER BY v.PlateNo, r.StartDate DESC;
END
GO

-- Report 4: income of each month in a year
-- example: EXEC sp_MonthlyIncome @Year = 2026
CREATE PROCEDURE sp_MonthlyIncome
    @Year INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT MONTH(p.PaymentDate) AS MonthNo,
           DATENAME(MONTH, p.PaymentDate) AS MonthName,
           COUNT(p.PaymentID) AS PaymentCount,
           SUM(p.Amount) AS TotalIncome
    FROM Payments p
    WHERE YEAR(p.PaymentDate) = @Year
    GROUP BY MONTH(p.PaymentDate), DATENAME(MONTH, p.PaymentDate)
    ORDER BY MonthNo;
END
GO

-- deletes a customer, the trigger trg_CustomerDelete writes it to DeletedCustomerRecords
-- after that we write the name of the user who deleted it
CREATE PROCEDURE sp_DeleteCustomer
    @CustomerID INT,
    @DeletedBy  NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM Customers WHERE CustomerID = @CustomerID;

    UPDATE DeletedCustomerRecords
    SET DeletedBy = @DeletedBy
    WHERE CustomerID = @CustomerID AND DeletedBy IS NULL;
END
GO

-- deletes a vehicle, the trigger trg_VehicleDelete writes it to DeletedVehicleRecords
CREATE PROCEDURE sp_DeleteVehicle
    @VehicleID INT,
    @DeletedBy NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM Vehicles WHERE VehicleID = @VehicleID;

    UPDATE DeletedVehicleRecords
    SET DeletedBy = @DeletedBy
    WHERE VehicleID = @VehicleID AND DeletedBy IS NULL;
END
GO

-- deletes a rental with its payments and writes it to DeletedRentalRecords
-- if the car was still rented it becomes Available again
CREATE PROCEDURE sp_DeleteRental
    @RentalID  INT,
    @DeletedBy NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Rentals WHERE RentalID = @RentalID)
    BEGIN
        RAISERROR('Rental record not found.', 16, 1);
        RETURN;
    END

    BEGIN TRANSACTION;

    -- 1) save the rental to the archive table
    INSERT INTO DeletedRentalRecords (RentalID, CustomerID, VehicleID, StartDate, EndDate, TotalPrice, DeletedBy)
    SELECT RentalID, CustomerID, VehicleID, StartDate, EndDate, TotalPrice, @DeletedBy
    FROM Rentals
    WHERE RentalID = @RentalID;

    -- 2) the car is free again if it was not returned yet
    UPDATE Vehicles
    SET Status = 'Available'
    WHERE VehicleID = (SELECT VehicleID FROM Rentals WHERE RentalID = @RentalID AND ReturnDate IS NULL);

    -- 3) delete the payments first (foreign key), then the rental
    DELETE FROM Payments WHERE RentalID = @RentalID;
    DELETE FROM Rentals WHERE RentalID = @RentalID;

    COMMIT TRANSACTION;
END
GO

-- returns the user if user name and password are correct (used by the login page)
-- passwords are stored as SHA-256 hashes, so the typed password is hashed before comparing
CREATE PROCEDURE sp_Login
    @UserName NVARCHAR(50),
    @Password NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT UserID, UserName, CanRead, CanInsert, CanUpdate, CanDelete
    FROM Users
    WHERE UserName = @UserName
      AND Password = CONVERT(NVARCHAR(100), HASHBYTES('SHA2_256', @Password), 2);
END
GO
