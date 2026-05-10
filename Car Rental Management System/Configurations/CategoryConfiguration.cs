using Car_Rental_Management_System.Models;  
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Car_Rental_Management_System.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Name).IsRequired().HasMaxLength(100);

            // Relationships
            builder.HasMany(c => c.Cars)
                   .WithOne(car => car.Category)
                   .HasForeignKey(car => car.CategoryId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
