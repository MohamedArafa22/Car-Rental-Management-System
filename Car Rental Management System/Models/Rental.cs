namespace Car_Rental_Management_System.Models
{
    public class Rental
    {
        public int Id { get; set; }
        public int CarId { get; set; }
        public int UserId { get; set; }
        public DateTime RentDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } // e.g., Booked, Ongoing, Completed, Cancelled

        // Navigation properties (optional)
        public Car Car { get; set; }
        public User User { get; set; }


    }
}
