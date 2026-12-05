-- =============================================
-- Car Rental Database Project
-- 05 - Views (used by the reports)
-- =============================================

USE RentalCarDB;
GO

-- Report 3: vehicles that can be rented now
CREATE VIEW vw_AvailableVehicles
AS
SELECT v.VehicleID, v.PlateNo, v.Brand, v.Model, v.ModelYear, v.Color, v.Km,
       c.CategoryName, c.DailyPrice
FROM Vehicles v
INNER JOIN Categories c ON c.CategoryID = v.CategoryID
WHERE v.Status = 'Available';
GO

-- Report 5: how many times each vehicle was rented and how much it earned
CREATE VIEW vw_MostRentedVehicles
AS
SELECT v.VehicleID, v.PlateNo, v.Brand, v.Model, c.CategoryName,
       COUNT(r.RentalID) AS RentalCount,
       ISNULL(SUM(r.TotalPrice), 0) AS TotalIncome
FROM Vehicles v
INNER JOIN Categories c ON c.CategoryID = v.CategoryID
LEFT JOIN Rentals r ON r.VehicleID = v.VehicleID
GROUP BY v.VehicleID, v.PlateNo, v.Brand, v.Model, c.CategoryName;
GO

-- all rentals with names instead of IDs (used on the Rentals page)
CREATE VIEW vw_RentalDetails
AS
SELECT r.RentalID, r.StartDate, r.EndDate, r.ReturnDate, r.TotalPrice,
       c.CustomerID, c.FirstName + ' ' + c.LastName AS CustomerName,
       v.VehicleID, v.PlateNo, v.Brand + ' ' + v.Model AS Vehicle,
       e.EmployeeID, e.FirstName + ' ' + e.LastName AS EmployeeName,
       CASE WHEN r.ReturnDate IS NULL THEN 'Active' ELSE 'Completed' END AS RentalStatus
FROM Rentals r
INNER JOIN Customers c ON c.CustomerID = r.CustomerID
INNER JOIN Vehicles v ON v.VehicleID = r.VehicleID
INNER JOIN Employees e ON e.EmployeeID = r.EmployeeID;
GO
