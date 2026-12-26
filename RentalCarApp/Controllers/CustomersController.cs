using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using RentalCarApp.Models;

namespace RentalCarApp.Controllers
{
    public class CustomersController : BaseController
    {
        public IActionResult Index(string search) // lists the customers, can search by name or TC no
        {
            if (!HasPermission("CanRead")) return NoPermission();

            string sql = @"SELECT * FROM Customers
                           WHERE @search IS NULL OR FirstName LIKE '%' + @search + '%'
                              OR LastName LIKE '%' + @search + '%' OR TCNo LIKE @search + '%'
                           ORDER BY FirstName, LastName";
            using (var con = Db.GetConnection())
            {
                var list = con.Query<Customer>(sql, new { search }).ToList();
                ViewBag.Search = search;
                return View(list);
            }
        }

        public IActionResult Create() // opens the empty form
        {
            if (!HasPermission("CanInsert")) return NoPermission();
            return View("Form", new Customer());
        }

        [HttpPost]
        public IActionResult Create(Customer c) // adds the new customer (INSERT)
        {
            if (!HasPermission("CanInsert")) return NoPermission();
            try
            {
                using (var con = Db.GetConnection())
                {
                    con.Execute(@"INSERT INTO Customers (FirstName, LastName, TCNo, Phone, Email, LicenseNo)
                                  VALUES (@FirstName, @LastName, @TCNo, @Phone, @Email, @LicenseNo)", c);
                }
                TempData["Message"] = "Customer added.";
                return RedirectToAction("Index");
            }
            catch (SqlException ex)
            {
                ViewBag.Error = ErrorText(ex);
                return View("Form", c);
            }
        }

        public IActionResult Edit(int id) // opens the form with the customer info
        {
            if (!HasPermission("CanUpdate")) return NoPermission();
            using (var con = Db.GetConnection())
            {
                var c = con.QueryFirstOrDefault<Customer>("SELECT * FROM Customers WHERE CustomerID = @id", new { id });
                return View("Form", c);
            }
        }

        [HttpPost]
        public IActionResult Edit(Customer c) // saves the changes (UPDATE)
        {
            if (!HasPermission("CanUpdate")) return NoPermission();
            try
            {
                using (var con = Db.GetConnection())
                {
                    con.Execute(@"UPDATE Customers SET FirstName = @FirstName, LastName = @LastName, TCNo = @TCNo,
                                  Phone = @Phone, Email = @Email, LicenseNo = @LicenseNo
                                  WHERE CustomerID = @CustomerID", c);
                }
                TempData["Message"] = "Customer updated.";
                return RedirectToAction("Index");
            }
            catch (SqlException ex)
            {
                ViewBag.Error = ErrorText(ex);
                return View("Form", c);
            }
        }

        [HttpPost]
        public IActionResult Delete(int id) // deletes the customer with sp_DeleteCustomer
        {
            if (!HasPermission("CanDelete")) return NoPermission();
            try
            {
                // the trigger trg_CustomerDelete copies the row to DeletedCustomerRecords
                using (var con = Db.GetConnection())
                {
                    con.Execute("sp_DeleteCustomer", new { CustomerID = id, DeletedBy = CurrentUser() },
                        commandType: System.Data.CommandType.StoredProcedure);
                }
                TempData["Message"] = "Customer deleted and saved to Deleted Records.";
            }
            catch (SqlException ex)
            {
                TempData["Error"] = ErrorText(ex);
            }
            return RedirectToAction("Index");
        }
    }
}
