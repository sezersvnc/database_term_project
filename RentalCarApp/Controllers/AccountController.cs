using Dapper;
using Microsoft.AspNetCore.Mvc;
using RentalCarApp.Models;

namespace RentalCarApp.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login() // shows the login page
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string userName, string password) // checks the user with sp_Login and saves the permissions in the session
        {
            User user;
            using (var con = Db.GetConnection())
            {
                user = con.QueryFirstOrDefault<User>("sp_Login",
                    new { UserName = userName, Password = password },
                    commandType: System.Data.CommandType.StoredProcedure);
            }

            if (user == null)
            {
                ViewBag.Error = "Wrong user name or password.";
                return View();
            }

            // save the user and the permissions in the session
            HttpContext.Session.SetString("UserName", user.UserName);
            HttpContext.Session.SetString("CanRead", user.CanRead ? "1" : "0");
            HttpContext.Session.SetString("CanInsert", user.CanInsert ? "1" : "0");
            HttpContext.Session.SetString("CanUpdate", user.CanUpdate ? "1" : "0");
            HttpContext.Session.SetString("CanDelete", user.CanDelete ? "1" : "0");

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout() // clears the session and goes back to login
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
