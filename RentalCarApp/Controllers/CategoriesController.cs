using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using RentalCarApp.Models;

namespace RentalCarApp.Controllers
{
    public class CategoriesController : BaseController
    {
        public IActionResult Index()
        {
            if (!HasPermission("CanRead")) return NoPermission();

            using (var con = Db.GetConnection())
            {
                var list = con.Query<Category>("SELECT * FROM Categories ORDER BY CategoryName").ToList();
                return View(list);
            }
        }

        public IActionResult Create()
        {
            if (!HasPermission("CanInsert")) return NoPermission();
            return View("Form", new Category());
        }

        [HttpPost]
        public IActionResult Create(Category c)
        {
            if (!HasPermission("CanInsert")) return NoPermission();
            try
            {
                using (var con = Db.GetConnection())
                {
                    con.Execute("INSERT INTO Categories (CategoryName, DailyPrice) VALUES (@CategoryName, @DailyPrice)", c);
                }
                TempData["Message"] = "Category added.";
                return RedirectToAction("Index");
            }
            catch (SqlException ex)
            {
                ViewBag.Error = ErrorText(ex);
                return View("Form", c);
            }
        }

        public IActionResult Edit(int id)
        {
            if (!HasPermission("CanUpdate")) return NoPermission();
            using (var con = Db.GetConnection())
            {
                var c = con.QueryFirstOrDefault<Category>("SELECT * FROM Categories WHERE CategoryID = @id", new { id });
                return View("Form", c);
            }
        }

        [HttpPost]
        public IActionResult Edit(Category c)
        {
            if (!HasPermission("CanUpdate")) return NoPermission();
            try
            {
                using (var con = Db.GetConnection())
                {
                    con.Execute("UPDATE Categories SET CategoryName = @CategoryName, DailyPrice = @DailyPrice WHERE CategoryID = @CategoryID", c);
                }
                TempData["Message"] = "Category updated.";
                return RedirectToAction("Index");
            }
            catch (SqlException ex)
            {
                ViewBag.Error = ErrorText(ex);
                return View("Form", c);
            }
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (!HasPermission("CanDelete")) return NoPermission();
            try
            {
                using (var con = Db.GetConnection())
                {
                    con.Execute("DELETE FROM Categories WHERE CategoryID = @id", new { id });
                }
                TempData["Message"] = "Category deleted.";
            }
            catch (SqlException)
            {
                // foreign key error: there are vehicles in this category
                TempData["Error"] = "This category has vehicles, it can not be deleted.";
            }
            return RedirectToAction("Index");
        }
    }
}
