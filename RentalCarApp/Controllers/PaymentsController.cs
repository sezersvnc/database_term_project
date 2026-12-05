using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using RentalCarApp.Models;

namespace RentalCarApp.Controllers
{
    public class PaymentsController : BaseController
    {
        public IActionResult Index()
        {
            if (!HasPermission("CanRead")) return NoPermission();

            string sql = @"SELECT p.*, d.CustomerName, d.PlateNo
                           FROM Payments p
                           INNER JOIN vw_RentalDetails d ON d.RentalID = p.RentalID
                           ORDER BY p.PaymentDate DESC";
            using (var con = Db.GetConnection())
            {
                var list = con.Query<Payment>(sql).ToList();
                return View(list);
            }
        }

        private void LoadRentals()
        {
            using (var con = Db.GetConnection())
            {
                ViewBag.Rentals = con.Query<Rental>("SELECT * FROM vw_RentalDetails ORDER BY RentalID DESC").ToList();
            }
        }

        public IActionResult Create(int? rentalId)
        {
            if (!HasPermission("CanInsert")) return NoPermission();
            LoadRentals();
            var p = new Payment { PaymentType = "Cash" };
            if (rentalId != null) p.RentalID = rentalId.Value;
            return View("Form", p);
        }

        [HttpPost]
        public IActionResult Create(Payment p)
        {
            if (!HasPermission("CanInsert")) return NoPermission();
            try
            {
                using (var con = Db.GetConnection())
                {
                    con.Execute(@"INSERT INTO Payments (RentalID, Amount, PaymentDate, PaymentType)
                                  VALUES (@RentalID, @Amount, @PaymentDate, @PaymentType)", p);
                }
                TempData["Message"] = "Payment added.";
                return RedirectToAction("Index");
            }
            catch (SqlException ex)
            {
                ViewBag.Error = ErrorText(ex);
                LoadRentals();
                return View("Form", p);
            }
        }

        public IActionResult Edit(int id)
        {
            if (!HasPermission("CanUpdate")) return NoPermission();
            LoadRentals();
            using (var con = Db.GetConnection())
            {
                var p = con.QueryFirstOrDefault<Payment>("SELECT * FROM Payments WHERE PaymentID = @id", new { id });
                return View("Form", p);
            }
        }

        [HttpPost]
        public IActionResult Edit(Payment p)
        {
            if (!HasPermission("CanUpdate")) return NoPermission();
            try
            {
                using (var con = Db.GetConnection())
                {
                    con.Execute(@"UPDATE Payments SET RentalID = @RentalID, Amount = @Amount, PaymentDate = @PaymentDate,
                                  PaymentType = @PaymentType WHERE PaymentID = @PaymentID", p);
                }
                TempData["Message"] = "Payment updated.";
                return RedirectToAction("Index");
            }
            catch (SqlException ex)
            {
                ViewBag.Error = ErrorText(ex);
                LoadRentals();
                return View("Form", p);
            }
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (!HasPermission("CanDelete")) return NoPermission();
            using (var con = Db.GetConnection())
            {
                con.Execute("DELETE FROM Payments WHERE PaymentID = @id", new { id });
            }
            TempData["Message"] = "Payment deleted.";
            return RedirectToAction("Index");
        }
    }
}
