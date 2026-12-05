-- =============================================
-- Car Rental Database Project
-- 01 - Create the database
-- =============================================

USE master;
GO

-- drop the old database if it exists (so the script can be run again)
IF DB_ID('RentalCarDB') IS NOT NULL
BEGIN
    ALTER DATABASE RentalCarDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE RentalCarDB;
END
GO

CREATE DATABASE RentalCarDB;
GO

USE RentalCarDB;
GO
