using System.Diagnostics;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using RentalCarApp.Models;

namespace RentalCarApp.Controllers
{
    // dashboard (main page)
    public class HomeController : BaseController
    {
        public IActionResult Index() // gets the numbers, charts and last rentals of the main page
        {
            using (var con = Db.GetConnection())
            {
                ViewBag.VehicleCount = con.ExecuteScalar<int>("SELECT COUNT(*) FROM Vehicles");
                ViewBag.AvailableCount = con.ExecuteScalar<int>("SELECT COUNT(*) FROM Vehicles WHERE Status = 'Available'");
                ViewBag.ActiveRentals = con.ExecuteScalar<int>("SELECT COUNT(*) FROM Rentals WHERE ReturnDate IS NULL");
                ViewBag.CustomerCount = con.ExecuteScalar<int>("SELECT COUNT(*) FROM Customers");
                ViewBag.YearIncome = con.ExecuteScalar<decimal>("SELECT ISNULL(SUM(Amount), 0) FROM Payments WHERE YEAR(PaymentDate) = YEAR(GETDATE())");

                // chart 1: monthly income of this year (12 months, empty months = 0)
                var income = con.Query("sp_MonthlyIncome", new { Year = DateTime.Today.Year },
                    commandType: System.Data.CommandType.StoredProcedure).ToList();
                var months = new decimal[12];
                foreach (var row in income)
                    months[(int)row.MonthNo - 1] = (decimal)row.TotalIncome;
                ViewBag.Months = months;

                // chart 2: vehicle status
                ViewBag.StatusList = con.Query("SELECT Status, COUNT(*) AS Total FROM Vehicles GROUP BY Status").ToList();

                // last 5 rentals
                ViewBag.LastRentals = con.Query<Rental>("SELECT TOP 5 * FROM vw_RentalDetails ORDER BY RentalID DESC").ToList();
            }
            return View();
        }

        public IActionResult Error() // shows the error page
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
