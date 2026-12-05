-- =============================================
-- Car Rental Database Project
-- 04 - Triggers
--   1) trg_RentalInsert   : FOR INSERT        on Rentals
--   2) trg_RentalReturn   : FOR UPDATE        on Rentals
--   3) trg_CustomerDelete : INSTEAD OF DELETE on Customers
--   4) trg_VehicleDelete  : INSTEAD OF DELETE on Vehicles
-- =============================================

USE RentalCarDB;
GO

-- 1) When a new rental is added:
--    - the car must be Available
--    - the dates must not overlap with another rental of the same car
--    - TotalPrice = number of days * daily price of the category
--    - the car status becomes 'Rented'
CREATE TRIGGER trg_RentalInsert
ON Rentals
FOR INSERT
AS
BEGIN
    SET NOCOUNT ON;

    -- check if the car is free (only for open rentals, ReturnDate is NULL)
    IF EXISTS (SELECT 1 FROM inserted i
               INNER JOIN Vehicles v ON v.VehicleID = i.VehicleID
               WHERE i.ReturnDate IS NULL AND v.Status <> 'Available')
    BEGIN
        RAISERROR('This vehicle is not available for rent.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    -- the same vehicle can not be rented to two customers on the same dates
    IF EXISTS (SELECT 1 FROM inserted i
               INNER JOIN Rentals r ON r.VehicleID = i.VehicleID
                                   AND r.RentalID <> i.RentalID
               WHERE r.StartDate < i.EndDate AND r.EndDate > i.StartDate)
    BEGIN
        RAISERROR('This vehicle is already rented on these dates.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    -- calculate the price (number of days * daily price)
    UPDATE r
    SET TotalPrice = DATEDIFF(DAY, i.StartDate, i.EndDate) * c.DailyPrice
    FROM Rentals r
    INNER JOIN inserted i ON i.RentalID = r.RentalID
    INNER JOIN Vehicles v ON v.VehicleID = i.VehicleID
    INNER JOIN Categories c ON c.CategoryID = v.CategoryID;

    -- the car is now rented
    UPDATE v
    SET Status = 'Rented'
    FROM Vehicles v
    INNER JOIN inserted i ON i.VehicleID = v.VehicleID
    WHERE i.ReturnDate IS NULL;
END
GO

-- 2) When the car is returned (ReturnDate is filled):
--    - if it is returned late, the price is calculated again with the real return date
--    - the car status becomes 'Available' again
CREATE TRIGGER trg_RentalReturn
ON Rentals
FOR UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT UPDATE(ReturnDate)
        RETURN;

    -- late return -> extra days are added to the price
    UPDATE r
    SET TotalPrice = DATEDIFF(DAY, i.StartDate, i.ReturnDate) * c.DailyPrice
    FROM Rentals r
    INNER JOIN inserted i ON i.RentalID = r.RentalID
    INNER JOIN deleted d ON d.RentalID = i.RentalID
    INNER JOIN Vehicles v ON v.VehicleID = i.VehicleID
    INNER JOIN Categories c ON c.CategoryID = v.CategoryID
    WHERE d.ReturnDate IS NULL AND i.ReturnDate > i.EndDate;

    UPDATE v
    SET Status = 'Available'
    FROM Vehicles v
    INNER JOIN inserted i ON i.VehicleID = v.VehicleID
    INNER JOIN deleted d ON d.RentalID = i.RentalID
    WHERE d.ReturnDate IS NULL AND i.ReturnDate IS NOT NULL;
END
GO

-- 3) Instead of deleting a customer directly:
--    - customers with rental records can not be deleted
--    - otherwise copy the row to DeletedCustomerRecords and then delete it
--    (DeletedBy is filled later by sp_DeleteCustomer)
CREATE TRIGGER trg_CustomerDelete
ON Customers
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM deleted d INNER JOIN Rentals r ON r.CustomerID = d.CustomerID)
    BEGIN
        RAISERROR('This customer has rental records and can not be deleted.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    INSERT INTO DeletedCustomerRecords (CustomerID, FirstName, LastName, TCNo, Phone)
    SELECT CustomerID, FirstName, LastName, TCNo, Phone
    FROM deleted;

    DELETE FROM Customers
    WHERE CustomerID IN (SELECT CustomerID FROM deleted);
END
GO

-- 4) Instead of deleting a vehicle directly:
--    - a rented car or a car with rental history can not be deleted
--    - otherwise copy the row to DeletedVehicleRecords and then delete it
CREATE TRIGGER trg_VehicleDelete
ON Vehicles
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM deleted WHERE Status = 'Rented')
    BEGIN
        RAISERROR('A rented vehicle can not be deleted.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM deleted d INNER JOIN Rentals r ON r.VehicleID = d.VehicleID)
    BEGIN
        RAISERROR('This vehicle has rental records and can not be deleted.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    INSERT INTO DeletedVehicleRecords (VehicleID, PlateNo, Brand, Model, ModelYear)
    SELECT VehicleID, PlateNo, Brand, Model, ModelYear
    FROM deleted;

    DELETE FROM Vehicles
    WHERE VehicleID IN (SELECT VehicleID FROM deleted);
END
GO
