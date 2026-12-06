-- =============================================
-- Car Rental Database Project
-- 07 - Sample data
-- =============================================

USE RentalCarDB;
GO

INSERT INTO Categories (CategoryName, DailyPrice) VALUES
('Economy', 900),
('Compact', 1200),
('SUV', 1800),
('Luxury', 3500);
GO

INSERT INTO Employees (FirstName, LastName, Phone, HireDate) VALUES
(N'Murat', N'Yılmaz', '05321112233', '2022-03-01'),
(N'Elif', N'Kaya', '05332223344', '2023-06-15'),
(N'Can', N'Demir', '05343334455', '2024-01-10'),
(N'Zeynep', N'Şahin', '05354445566', '2025-09-01');
GO

INSERT INTO Vehicles (CategoryID, PlateNo, Brand, Model, ModelYear, Color, Km) VALUES
(1, '34 ABC 101', 'Fiat', 'Egea', 2022, 'White', 45200),
(1, '34 ABC 102', 'Renault', 'Clio', 2021, 'Red', 61800),
(1, '34 ABC 103', 'Hyundai', 'i20', 2023, 'Grey', 22300),
(1, '06 DEF 201', 'Dacia', 'Sandero', 2022, 'Blue', 38900),
(2, '34 KLM 301', 'Toyota', 'Corolla', 2023, 'White', 18700),
(2, '34 KLM 302', 'Volkswagen', 'Golf', 2022, 'Black', 33400),
(2, '35 GHI 303', 'Honda', 'Civic', 2023, 'Grey', 15100),
(2, '35 GHI 304', 'Renault', 'Megane', 2021, 'White', 70250),
(3, '34 SUV 401', 'Nissan', 'Qashqai', 2023, 'Black', 27600),
(3, '34 SUV 402', 'Peugeot', '3008', 2022, 'Grey', 41000),
(3, '06 SUV 403', 'Dacia', 'Duster', 2024, 'Orange', 9800),
(3, '06 SUV 404', 'Hyundai', 'Tucson', 2023, 'White', 21500),
(4, '34 LUX 501', 'BMW', '520i', 2023, 'Black', 16400),
(4, '34 LUX 502', 'Mercedes-Benz', 'E200', 2022, 'Silver', 29900),
(4, '35 LUX 503', 'Audi', 'A6', 2023, 'Black', 12700),
(1, '34 ABC 104', 'Toyota', 'Yaris', 2024, 'Red', 5200);
GO

INSERT INTO Customers (FirstName, LastName, TCNo, Phone, Email, LicenseNo) VALUES
(N'Ahmet', N'Yıldız', '12345678901', '05301234567', 'ahmet.yildiz@mail.com', 'B-100201'),
(N'Ayşe', N'Kara', '23456789012', '05312345678', 'ayse.kara@mail.com', 'B-100202'),
(N'Mehmet', N'Öztürk', '34567890123', '05323456789', 'mehmet.ozturk@mail.com', 'B-100203'),
(N'Fatma', N'Çelik', '45678901234', '05334567890', NULL, 'B-100204'),
(N'Ali', N'Aydın', '56789012345', '05345678901', 'ali.aydin@mail.com', 'B-100205'),
(N'Zehra', N'Arslan', '67890123456', '05356789012', 'zehra.arslan@mail.com', 'B-100206'),
(N'Emre', N'Doğan', '78901234567', '05367890123', NULL, 'B-100207'),
(N'Selin', N'Koç', '89012345678', '05378901234', 'selin.koc@mail.com', 'B-100208'),
(N'Burak', N'Kurt', '90123456789', '05389012345', 'burak.kurt@mail.com', 'B-100209'),
(N'Merve', N'Özdemir', '10234567890', '05390123456', 'merve.ozdemir@mail.com', 'B-100210'),
(N'Hakan', N'Polat', '11234567890', '05401234567', NULL, 'B-100211'),
(N'Esra', N'Aksoy', '12234567890', '05412345678', 'esra.aksoy@mail.com', 'B-100212'),
(N'Oğuz', N'Yalçın', '13234567890', '05423456789', 'oguz.yalcin@mail.com', 'B-100213'),
(N'Büşra', N'Güneş', '14234567890', '05434567890', NULL, 'B-100214'),
(N'Kerem', N'Erdem', '15234567890', '05445678901', 'kerem.erdem@mail.com', 'B-100215'),
(N'Deniz', N'Aktaş', '16234567890', '05456789012', 'deniz.aktas@mail.com', 'B-100216');
GO

-- completed rentals (ReturnDate is filled)
-- TotalPrice is calculated by the trigger trg_RentalInsert
INSERT INTO Rentals (VehicleID, CustomerID, EmployeeID, StartDate, EndDate, ReturnDate) VALUES
(1, 1, 1, '2026-01-05', '2026-01-08', '2026-01-08'),
(5, 2, 2, '2026-01-12', '2026-01-15', '2026-01-15'),
(9, 3, 1, '2026-01-20', '2026-01-25', '2026-01-25'),
(13, 4, 3, '2026-02-02', '2026-02-04', '2026-02-04'),
(2, 5, 2, '2026-02-10', '2026-02-14', '2026-02-14'),
(6, 6, 4, '2026-02-18', '2026-02-20', '2026-02-20'),
(10, 7, 1, '2026-03-03', '2026-03-10', '2026-03-10'),
(1, 8, 3, '2026-03-15', '2026-03-18', '2026-03-18'),
(14, 9, 2, '2026-04-01', '2026-04-03', '2026-04-03'),
(3, 10, 4, '2026-04-08', '2026-04-12', '2026-04-12'),
(9, 11, 1, '2026-04-20', '2026-04-27', '2026-04-27'),
(7, 1, 2, '2026-05-05', '2026-05-09', '2026-05-09'),
(11, 12, 3, '2026-05-15', '2026-05-22', '2026-05-22'),
(5, 13, 1, '2026-06-01', '2026-06-05', '2026-06-05'),
(15, 14, 4, '2026-06-12', '2026-06-14', '2026-06-14'),
(1, 15, 2, '2026-07-01', '2026-07-06', '2026-07-06'),
(9, 2, 3, '2026-07-10', '2026-07-17', '2026-07-17'),
(12, 3, 1, '2026-08-03', '2026-08-10', '2026-08-10'),
(4, 5, 2, '2026-08-15', '2026-08-18', '2026-08-18'),
(13, 6, 4, '2026-09-05', '2026-09-07', '2026-09-07'),
(8, 7, 1, '2026-10-01', '2026-10-04', '2026-10-04'),
(5, 9, 3, '2026-10-20', '2026-10-24', '2026-10-24'),
(10, 1, 2, '2026-11-10', '2026-11-15', '2026-11-15'),
(2, 11, 4, '2026-11-22', '2026-11-25', '2026-11-25');
GO

-- payments of the completed rentals
INSERT INTO Payments (RentalID, Amount, PaymentDate, PaymentType)
SELECT RentalID, TotalPrice, ReturnDate,
       CASE WHEN RentalID % 3 = 0 THEN 'Cash' ELSE 'Credit Card' END
FROM Rentals
WHERE ReturnDate IS NOT NULL;
GO

-- active rentals (cars are still with the customers)
-- the trigger changes the status of these cars to 'Rented'
INSERT INTO Rentals (VehicleID, CustomerID, EmployeeID, StartDate, EndDate) VALUES
(6, 4, 1, '2026-12-01', '2026-12-06'),
(11, 8, 2, '2026-12-02', '2026-12-09'),
(14, 10, 3, '2026-12-03', '2026-12-05');
GO

-- one car is in the service
UPDATE Vehicles SET Status = 'Maintenance' WHERE PlateNo = '35 GHI 303';
GO

-- application users (passwords are stored as SHA-256 hashes: admin123 / staff123 / viewer123)
INSERT INTO Users (UserName, Password, CanRead, CanInsert, CanUpdate, CanDelete) VALUES
('Admin',  CONVERT(NVARCHAR(100), HASHBYTES('SHA2_256', N'admin123'), 2),  1, 1, 1, 1),
('staff',  CONVERT(NVARCHAR(100), HASHBYTES('SHA2_256', N'staff123'), 2),  1, 1, 1, 0),
('viewer', CONVERT(NVARCHAR(100), HASHBYTES('SHA2_256', N'viewer123'), 2), 1, 0, 0, 0);
GO
