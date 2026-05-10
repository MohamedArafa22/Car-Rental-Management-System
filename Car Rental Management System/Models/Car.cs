namespace Car_Rental_Management_System.Models
{
    public class Car
    {
        public int Id { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public string NumberPlate { get; set; }
        public decimal DailyRate { get; set; }

        public bool IsAvailable { get; set; }
        public int CategoryId { get; set; }
        // Navigation properties (optional)
        public Category Category { get; set; }
        public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
        public ICollection<Image> Images { get; set; } = new List<Image>();



    }
}
