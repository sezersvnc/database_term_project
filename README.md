# Car Rental System (RentalCarDB) – DBMS Project

ASP.NET Core MVC (.NET 9) front end + SQL Server back end.

## Setup
1. Install SQL Server (Express/Developer is fine) and the .NET 9 SDK.
2. Create the database: in `sql/` run `sqlcmd -S localhost -E -i 00_run_all.sql`
   (or run 01..07 in SSMS one by one). Use `-S .\SQLEXPRESS` for Express.
3. Check the connection strings in `RentalCarApp/appsettings.json`.
4. `cd RentalCarApp && dotnet run` → http://localhost:5028

## Logins
| User | Password | Rights |
|---|---|---|
| Admin | admin123 | everything + user management + backup/restore |
| staff | staff123 | read, insert, update |
| viewer | viewer123 | read only |

Passwords are stored as SHA-256 hashes.

## Protocol checklist
| # | Requirement | Where |
|---|---|---|
| 1-2 | ER diagram, relational schema | `docs/diagrams` |
| 4a | ≥4 tables, PK/FK, identity, index, default, constraint | `sql/02_tables.sql`, `03_indexes.sql` |
| 4b | ≥3 triggers (FOR + INSTEAD OF; insert/update/delete) | `sql/04_triggers.sql` (4 triggers) |
| 4c | 5 reports, ≥2 stored-procedure searches | Reports menu; `sp_SearchCustomer`, `sp_RentalsByPlate`, `sp_MonthlyIncome` |
| 4d | Save report as PDF/Excel | "Save as PDF / Excel" buttons (QuestPDF, ClosedXML) |
| 5 | Admin user/authorization | Users menu |
| 6 | Delete procedures → "Deleted X Records" | `sp_DeleteCustomer/Vehicle/Rental`, Deleted Records menu |
| 7 | Import/export (writes to tables) | Import/Export menu, `sample_files/` |
| 8 | Backup / Restore buttons | Backup menu (Admin) |
| 9 | Report with diagrams, tables, triggers, SPs, screens | `docs/` |
