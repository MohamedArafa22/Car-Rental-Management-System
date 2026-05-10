namespace Car_Rental_Management_System.Models
{
    public class Image
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; }
        public int CarId { get; set; }

        // Navigation property (optional)
        public Car Car { get; set; }
    }
}
