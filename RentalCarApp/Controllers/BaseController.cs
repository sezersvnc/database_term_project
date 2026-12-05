using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace RentalCarApp.Controllers
{
    // all pages (except login) inherit from this class
    // it checks if the user is logged in and has the permissions
    public class BaseController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (HttpContext.Session.GetString("UserName") == null)
            {
                context.Result = RedirectToAction("Login", "Account");
                return;
            }
            base.OnActionExecuting(context);
        }

        protected string CurrentUser()
        {
            return HttpContext.Session.GetString("UserName");
        }

        protected bool IsAdmin()
        {
            return CurrentUser() == "Admin";
        }

        // permission = "CanRead", "CanInsert", "CanUpdate" or "CanDelete"
        protected bool HasPermission(string permission)
        {
            if (IsAdmin())
                return true;
            return HttpContext.Session.GetString(permission) == "1";
        }

        // a trigger error has 2 messages (ours + "The transaction ended in the trigger..."),
        // we only show the first one
        protected string ErrorText(Microsoft.Data.SqlClient.SqlException ex)
        {
            return ex.Errors[0].Message;
        }

        protected IActionResult NoPermission()
        {
            TempData["Error"] = "You do not have permission for this operation.";
            return RedirectToAction("Index", "Home");
        }
    }
}
