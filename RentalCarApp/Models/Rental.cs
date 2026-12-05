namespace RentalCarApp.Models
{
    public class Rental
    {
        public int RentalID { get; set; }
        public int VehicleID { get; set; }
        public int CustomerID { get; set; }
        public int EmployeeID { get; set; }
        public DateTime StartDate { get; set; } = DateTime.Today;
        public DateTime EndDate { get; set; } = DateTime.Today.AddDays(1);
        public DateTime? ReturnDate { get; set; }
        public decimal? TotalPrice { get; set; }

        // these come from the view vw_RentalDetails
        public string CustomerName { get; set; }
        public string PlateNo { get; set; }
        public string Vehicle { get; set; }
        public string EmployeeName { get; set; }
        public string RentalStatus { get; set; }
    }
}
