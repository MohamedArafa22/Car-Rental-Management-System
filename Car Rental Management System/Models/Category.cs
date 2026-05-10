namespace Car_Rental_Management_System.Models
{
    public class Category
    {
        public int Id { get; set; }

        public string Name { get; set; }

        // Navigation properties (optional)
        public ICollection<Car> Cars { get; set; } = new List<Car>();


    }
}
