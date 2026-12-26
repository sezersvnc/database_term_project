using System.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using RentalCarApp.Models;

namespace RentalCarApp.Controllers
{
    // 5 reports, every report can be saved as PDF or Excel (export = "pdf" or "xlsx")
    public class ReportsController : BaseController
    {
        public IActionResult Index() // shows the list of reports
        {
            if (!HasPermission("CanRead")) return NoPermission();
            return View();
        }

        // if export is set, return the file, otherwise show the page
        private IActionResult ShowOrExport(DataTable table, string title, string export, string viewName)
        {
            string fileName = title.Replace(" ", "_") + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm");

            if (export == "pdf")
                return File(ExportHelper.ToPdf(table, title), "application/pdf", fileName + ".pdf");

            if (export == "xlsx")
                return File(ExportHelper.ToExcel(table, title),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName + ".xlsx");

            ViewBag.Title = title;
            return View(viewName, table);
        }

        // Report 1 - stored procedure sp_SearchCustomer
        public IActionResult CustomerSearch(string firstName, string lastName, string export)
        {
            if (!HasPermission("CanRead")) return NoPermission();
            ViewBag.FirstName = firstName;
            ViewBag.LastName = lastName;

            var table = Db.GetTable("sp_SearchCustomer", new { FirstName = firstName, LastName = lastName }, true);
            return ShowOrExport(table, "Customer Search", export, "CustomerSearch");
        }

        // Report 2 - stored procedure sp_RentalsByPlate
        public IActionResult RentalsByPlate(string plateNo, string export)
        {
            if (!HasPermission("CanRead")) return NoPermission();
            ViewBag.PlateNo = plateNo;

            var table = new DataTable();
            if (!string.IsNullOrEmpty(plateNo))
                table = Db.GetTable("sp_RentalsByPlate", new { PlateNo = plateNo }, true);
            return ShowOrExport(table, "Rental History by Plate", export, "RentalsByPlate");
        }

        // Report 3 - view vw_AvailableVehicles
        public IActionResult AvailableVehicles(int? categoryId, string export)
        {
            if (!HasPermission("CanRead")) return NoPermission();
            ViewBag.CategoryId = categoryId;
            using (var con = Db.GetConnection())
            {
                ViewBag.Categories = con.Query<Category>("SELECT * FROM Categories ORDER BY CategoryName").ToList();
            }

            string sql = @"SELECT PlateNo, Brand, Model, ModelYear, Color, Km, CategoryName, DailyPrice
                           FROM vw_AvailableVehicles v
                           WHERE @categoryId IS NULL OR v.CategoryName = (SELECT CategoryName FROM Categories WHERE CategoryID = @categoryId)
                           ORDER BY CategoryName, Brand";
            var table = Db.GetTable(sql, new { categoryId });
            return ShowOrExport(table, "Available Vehicles", export, "AvailableVehicles");
        }

        // Report 4 - stored procedure sp_MonthlyIncome
        public IActionResult MonthlyIncome(int? year, string export)
        {
            if (!HasPermission("CanRead")) return NoPermission();
            if (year == null) year = DateTime.Today.Year;
            ViewBag.Year = year;

            var table = Db.GetTable("sp_MonthlyIncome", new { Year = year }, true);
            return ShowOrExport(table, "Monthly Income " + year, export, "MonthlyIncome");
        }

        // Report 5 - view vw_MostRentedVehicles
        public IActionResult MostRented(string export)
        {
            if (!HasPermission("CanRead")) return NoPermission();

            var table = Db.GetTable(@"SELECT PlateNo, Brand, Model, CategoryName, RentalCount, TotalIncome
                                      FROM vw_MostRentedVehicles
                                      ORDER BY RentalCount DESC, TotalIncome DESC");
            return ShowOrExport(table, "Most Rented Vehicles", export, "MostRented");
        }
    }
}
