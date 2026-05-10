using Car_Rental_Management_System.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Car_Rental_Management_System
{
    public class AppDbContext : DbContext 
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        
        public DbSet<Models.User> Users { get; set; }
        public DbSet<Models.Car> Cars { get; set; }
        public DbSet<Models.Category> Categories { get; set; }
        public DbSet<Models.Rental> Rentals { get; set; }

        public DbSet<Models.Image> Images { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UserConfiguration());   
            modelBuilder.ApplyConfiguration(new CarConfiguration());
            modelBuilder.ApplyConfiguration(new CategoryConfiguration());
            modelBuilder.ApplyConfiguration(new ImageConfiguration());
            modelBuilder.ApplyConfiguration(new RentalConfiguration());
        }






    }
}
