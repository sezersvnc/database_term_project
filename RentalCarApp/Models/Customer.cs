namespace RentalCarApp.Models
{
    public class Customer
    {
        public int CustomerID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string TCNo { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string LicenseNo { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
