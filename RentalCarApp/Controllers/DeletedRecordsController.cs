using Microsoft.AspNetCore.Mvc;

namespace RentalCarApp.Controllers
{
    // shows the 3 archive tables (filled by the triggers and sp_DeleteRental)
    public class DeletedRecordsController : BaseController
    {
        public IActionResult Index() // lists the deleted customers, vehicles and rentals
        {
            if (!HasPermission("CanRead")) return NoPermission();

            ViewBag.Customers = Db.GetTable("SELECT * FROM DeletedCustomerRecords ORDER BY DeletedDate DESC");
            ViewBag.Vehicles = Db.GetTable("SELECT * FROM DeletedVehicleRecords ORDER BY DeletedDate DESC");
            ViewBag.Rentals = Db.GetTable("SELECT * FROM DeletedRentalRecords ORDER BY DeletedDate DESC");
            return View();
        }
    }
}
