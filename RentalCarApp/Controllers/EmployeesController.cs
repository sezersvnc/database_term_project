using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using RentalCarApp.Models;

namespace RentalCarApp.Controllers
{
    public class EmployeesController : BaseController
    {
        public IActionResult Index() // lists the employees
        {
            if (!HasPermission("CanRead")) return NoPermission();
            using (var con = Db.GetConnection())
            {
                var list = con.Query<Employee>("SELECT * FROM Employees ORDER BY FirstName").ToList();
                return View(list);
            }
        }

        public IActionResult Create() // opens the empty form
        {
            if (!HasPermission("CanInsert")) return NoPermission();
            return View("Form", new Employee());
        }

        [HttpPost]
        public IActionResult Create(Employee e) // adds the new employee (INSERT)
        {
            if (!HasPermission("CanInsert")) return NoPermission();
            try
            {
                using (var con = Db.GetConnection())
                {
                    con.Execute("INSERT INTO Employees (FirstName, LastName, Phone, HireDate) VALUES (@FirstName, @LastName, @Phone, @HireDate)", e);
                }
                TempData["Message"] = "Employee added.";
                return RedirectToAction("Index");
            }
            catch (SqlException ex)
            {
                ViewBag.Error = ErrorText(ex);
                return View("Form", e);
            }
        }

        public IActionResult Edit(int id) // opens the form with the employee info
        {
            if (!HasPermission("CanUpdate")) return NoPermission();
            using (var con = Db.GetConnection())
            {
                var e = con.QueryFirstOrDefault<Employee>("SELECT * FROM Employees WHERE EmployeeID = @id", new { id });
                return View("Form", e);
            }
        }

        [HttpPost]
        public IActionResult Edit(Employee e) // saves the changes (UPDATE)
        {
            if (!HasPermission("CanUpdate")) return NoPermission();
            try
            {
                using (var con = Db.GetConnection())
                {
                    con.Execute("UPDATE Employees SET FirstName = @FirstName, LastName = @LastName, Phone = @Phone, HireDate = @HireDate WHERE EmployeeID = @EmployeeID", e);
                }
                TempData["Message"] = "Employee updated.";
                return RedirectToAction("Index");
            }
            catch (SqlException ex)
            {
                ViewBag.Error = ErrorText(ex);
                return View("Form", e);
            }
        }

        [HttpPost]
        public IActionResult Delete(int id) // deletes the employee if there are no rentals
        {
            if (!HasPermission("CanDelete")) return NoPermission();
            try
            {
                using (var con = Db.GetConnection())
                {
                    con.Execute("DELETE FROM Employees WHERE EmployeeID = @id", new { id });
                }
                TempData["Message"] = "Employee deleted.";
            }
            catch (SqlException)
            {
                TempData["Error"] = "This employee has rental records, it can not be deleted.";
            }
            return RedirectToAction("Index");
        }
    }
}
