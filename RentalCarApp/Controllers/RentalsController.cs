using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using RentalCarApp.Models;

namespace RentalCarApp.Controllers
{
    public class RentalsController : BaseController
    {
        // status = "Active", "Completed" or empty for all
        public IActionResult Index(string status) // lists the rentals from vw_RentalDetails
        {
            if (!HasPermission("CanRead")) return NoPermission();

            string sql = @"SELECT * FROM vw_RentalDetails
                           WHERE @status IS NULL OR @status = '' OR RentalStatus = @status
                           ORDER BY StartDate DESC";
            using (var con = Db.GetConnection())
            {
                var list = con.Query<Rental>(sql, new { status }).ToList();
                ViewBag.Status = status;
                return View(list);
            }
        }

        // fills the dropdowns of the rental form
        private void LoadLists()
        {
            using (var con = Db.GetConnection())
            {
                ViewBag.Customers = con.Query<Customer>("SELECT * FROM Customers ORDER BY FirstName, LastName").ToList();
                ViewBag.Employees = con.Query<Employee>("SELECT * FROM Employees ORDER BY FirstName").ToList();
                ViewBag.Vehicles = con.Query<Vehicle>("SELECT * FROM vw_AvailableVehicles ORDER BY Brand, Model").ToList();
            }
        }

        public IActionResult Create() // opens the new rental form
        {
            if (!HasPermission("CanInsert")) return NoPermission();
            LoadLists();
            return View(new Rental());
        }

        [HttpPost]
        public IActionResult Create(Rental r) // adds the rental (INSERT), the trigger sets price and status
        {
            if (!HasPermission("CanInsert")) return NoPermission();
            try
            {
                // TotalPrice and the vehicle status are set by the trigger trg_RentalInsert
                using (var con = Db.GetConnection())
                {
                    con.Execute(@"INSERT INTO Rentals (VehicleID, CustomerID, EmployeeID, StartDate, EndDate)
                                  VALUES (@VehicleID, @CustomerID, @EmployeeID, @StartDate, @EndDate)", r);
                }
                TempData["Message"] = "Rental saved. The vehicle is now Rented.";
                return RedirectToAction("Index");
            }
            catch (SqlException ex)
            {
                ViewBag.Error = ErrorText(ex);
                LoadLists();
                return View(r);
            }
        }

        public IActionResult Return(int id) // opens the return form
        {
            if (!HasPermission("CanUpdate")) return NoPermission();
            using (var con = Db.GetConnection())
            {
                var r = con.QueryFirstOrDefault<Rental>("SELECT * FROM vw_RentalDetails WHERE RentalID = @id", new { id });
                r.ReturnDate = DateTime.Today;
                return View(r);
            }
        }

        [HttpPost]
        public IActionResult Return(int rentalID, DateTime returnDate) // saves the return date (UPDATE)
        {
            if (!HasPermission("CanUpdate")) return NoPermission();
            try
            {
                // the trigger trg_RentalReturn makes the vehicle Available again
                using (var con = Db.GetConnection())
                {
                    con.Execute("UPDATE Rentals SET ReturnDate = @returnDate WHERE RentalID = @rentalID", new { rentalID, returnDate });
                }
                TempData["Message"] = "The vehicle is returned.";
            }
            catch (SqlException ex)
            {
                TempData["Error"] = ErrorText(ex);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id) // deletes the rental with sp_DeleteRental
        {
            if (!HasPermission("CanDelete")) return NoPermission();
            try
            {
                using (var con = Db.GetConnection())
                {
                    con.Execute("sp_DeleteRental", new { RentalID = id, DeletedBy = CurrentUser() },
                        commandType: System.Data.CommandType.StoredProcedure);
                }
                TempData["Message"] = "Rental deleted and saved to Deleted Records.";
            }
            catch (SqlException ex)
            {
                TempData["Error"] = ErrorText(ex);
            }
            return RedirectToAction("Index");
        }
    }
}
