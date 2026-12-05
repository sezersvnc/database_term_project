namespace RentalCarApp.Models
{
    public class Vehicle
    {
        public int VehicleID { get; set; }
        public int CategoryID { get; set; }
        public string PlateNo { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public int ModelYear { get; set; }
        public string Color { get; set; }
        public int Km { get; set; }
        public string Status { get; set; }

        // comes from the join with Categories (only for showing)
        public string CategoryName { get; set; }
    }
}
