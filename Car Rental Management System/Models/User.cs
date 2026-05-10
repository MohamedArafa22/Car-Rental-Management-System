namespace Car_Rental_Management_System.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } // e.g., Admin, Customer
        public DateTime CreatedAt { get; set; }


        // Navigation properties (optional)
        public ICollection<Rental> Rentals { get; set; } = new List<Rental>();

    }
}
