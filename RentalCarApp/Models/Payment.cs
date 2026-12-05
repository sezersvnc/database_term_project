namespace RentalCarApp.Models
{
    public class Payment
    {
        public int PaymentID { get; set; }
        public int RentalID { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.Now;
        public string PaymentType { get; set; }

        // only for showing in the list
        public string CustomerName { get; set; }
        public string PlateNo { get; set; }
    }
}
