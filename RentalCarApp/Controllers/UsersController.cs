using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using RentalCarApp.Models;

namespace RentalCarApp.Controllers
{
    // user definition and authorization, only the user "Admin" can open this page
    public class UsersController : BaseController
    {
        public IActionResult Index() // lists the users
        {
            if (!IsAdmin()) return NoPermission();
            using (var con = Db.GetConnection())
            {
                var list = con.Query<User>("SELECT * FROM Users ORDER BY UserID").ToList();
                return View(list);
            }
        }

        public IActionResult Create() // opens the empty form
        {
            if (!IsAdmin()) return NoPermission();
            return View("Form", new User());
        }

        [HttpPost]
        public IActionResult Create(User u) // adds the new user, the password is hashed
        {
            if (!IsAdmin()) return NoPermission();
            if (string.IsNullOrEmpty(u.Password))
            {
                ViewBag.Error = "Password is required.";
                return View("Form", u);
            }
            try
            {
                using (var con = Db.GetConnection())
                {
                    con.Execute(@"INSERT INTO Users (UserName, Password, CanRead, CanInsert, CanUpdate, CanDelete)
                                  VALUES (@UserName, CONVERT(NVARCHAR(100), HASHBYTES('SHA2_256', @Password), 2), @CanRead, @CanInsert, @CanUpdate, @CanDelete)", u);
                }
                TempData["Message"] = "User " + u.UserName + " created.";
                return RedirectToAction("Index");
            }
            catch (SqlException ex)
            {
                ViewBag.Error = ErrorText(ex);
                return View("Form", u);
            }
        }

        public IActionResult Edit(int id) // opens the form with the user info
        {
            if (!IsAdmin()) return NoPermission();
            using (var con = Db.GetConnection())
            {
                var u = con.QueryFirstOrDefault<User>("SELECT * FROM Users WHERE UserID = @id", new { id });
                u.Password = ""; // we don't show the old password
                return View("Form", u);
            }
        }

        [HttpPost]
        public IActionResult Edit(User u) // saves the changes and the new password if written
        {
            if (!IsAdmin()) return NoPermission();
            try
            {
                using (var con = Db.GetConnection())
                {
                    con.Execute(@"UPDATE Users SET UserName = @UserName, CanRead = @CanRead, CanInsert = @CanInsert,
                                  CanUpdate = @CanUpdate, CanDelete = @CanDelete WHERE UserID = @UserID", u);

                    // change the password only if a new one is written
                    if (!string.IsNullOrEmpty(u.Password))
                        con.Execute("UPDATE Users SET Password = CONVERT(NVARCHAR(100), HASHBYTES('SHA2_256', @Password), 2) WHERE UserID = @UserID", u);
                }
                TempData["Message"] = "User " + u.UserName + " updated.";
                return RedirectToAction("Index");
            }
            catch (SqlException ex)
            {
                ViewBag.Error = ErrorText(ex);
                return View("Form", u);
            }
        }

        [HttpPost]
        public IActionResult Delete(int id) // deletes the user, Admin can not be deleted
        {
            if (!IsAdmin()) return NoPermission();
            using (var con = Db.GetConnection())
            {
                // the Admin user can not be deleted
                int count = con.Execute("DELETE FROM Users WHERE UserID = @id AND UserName <> 'Admin'", new { id });
                if (count == 0)
                    TempData["Error"] = "The Admin user can not be deleted.";
                else
                    TempData["Message"] = "User deleted.";
            }
            return RedirectToAction("Index");
        }
    }
}
