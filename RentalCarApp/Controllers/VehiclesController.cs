using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using RentalCarApp.Models;

namespace RentalCarApp.Controllers
{
    public class VehiclesController : BaseController
    {
        public IActionResult Index(string search) // lists the vehicles, can search by plate or brand
        {
            if (!HasPermission("CanRead")) return NoPermission();

            string sql = @"SELECT v.*, c.CategoryName
                           FROM Vehicles v
                           INNER JOIN Categories c ON c.CategoryID = v.CategoryID
                           WHERE @search IS NULL OR v.PlateNo LIKE '%' + @search + '%' OR v.Brand LIKE '%' + @search + '%'
                           ORDER BY v.PlateNo";
            using (var con = Db.GetConnection())
            {
                var list = con.Query<Vehicle>(sql, new { search }).ToList();
                ViewBag.Search = search;
                return View(list);
            }
        }

        // fills the category dropdown
        private void LoadCategories()
        {
            using (var con = Db.GetConnection())
            {
                ViewBag.Categories = con.Query<Category>("SELECT * FROM Categories ORDER BY CategoryName").ToList();
            }
        }

        public IActionResult Create() // opens the empty form
        {
            if (!HasPermission("CanInsert")) return NoPermission();
            LoadCategories();
            return View("Form", new Vehicle { ModelYear = DateTime.Today.Year, Status = "Available" });
        }

        [HttpPost]
        public IActionResult Create(Vehicle v) // adds the new vehicle (INSERT)
        {
            if (!HasPermission("CanInsert")) return NoPermission();
            try
            {
                using (var con = Db.GetConnection())
                {
                    con.Execute(@"INSERT INTO Vehicles (CategoryID, PlateNo, Brand, Model, ModelYear, Color, Km)
                                  VALUES (@CategoryID, @PlateNo, @Brand, @Model, @ModelYear, @Color, @Km)", v);
                }
                TempData["Message"] = "Vehicle added.";
                return RedirectToAction("Index");
            }
            catch (SqlException ex)
            {
                ViewBag.Error = ErrorText(ex);
                LoadCategories();
                return View("Form", v);
            }
        }

        public IActionResult Edit(int id) // opens the form with the vehicle info
        {
            if (!HasPermission("CanUpdate")) return NoPermission();
            LoadCategories();
            using (var con = Db.GetConnection())
            {
                var v = con.QueryFirstOrDefault<Vehicle>("SELECT * FROM Vehicles WHERE VehicleID = @id", new { id });
                return View("Form", v);
            }
        }

        [HttpPost]
        public IActionResult Edit(Vehicle v) // saves the changes (UPDATE)
        {
            if (!HasPermission("CanUpdate")) return NoPermission();
            try
            {
                using (var con = Db.GetConnection())
                {
                    con.Execute(@"UPDATE Vehicles SET CategoryID = @CategoryID, PlateNo = @PlateNo, Brand = @Brand,
                                  Model = @Model, ModelYear = @ModelYear, Color = @Color, Km = @Km, Status = @Status
                                  WHERE VehicleID = @VehicleID", v);
                }
                TempData["Message"] = "Vehicle updated.";
                return RedirectToAction("Index");
            }
            catch (SqlException ex)
            {
                ViewBag.Error = ErrorText(ex);
                LoadCategories();
                return View("Form", v);
            }
        }

        [HttpPost]
        public IActionResult Delete(int id) // deletes the vehicle with sp_DeleteVehicle
        {
            if (!HasPermission("CanDelete")) return NoPermission();
            try
            {
                // the trigger trg_VehicleDelete copies the row to DeletedVehicleRecords
                using (var con = Db.GetConnection())
                {
                    con.Execute("sp_DeleteVehicle", new { VehicleID = id, DeletedBy = CurrentUser() },
                        commandType: System.Data.CommandType.StoredProcedure);
                }
                TempData["Message"] = "Vehicle deleted and saved to Deleted Records.";
            }
            catch (SqlException ex)
            {
                // message comes from the trigger (RAISERROR)
                TempData["Error"] = ErrorText(ex);
            }
            return RedirectToAction("Index");
        }
    }
}
