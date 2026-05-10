
using Car_Rental_Management_System.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Car_Rental_Management_System.Configurations

{
    public class CarConfiguration: IEntityTypeConfiguration<Car>
    {
        public void Configure (EntityTypeBuilder<Car> builder)
        {

            builder.HasKey(c => c.Id);
            builder.Property(c => c.Make).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Model).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Year).IsRequired();
            builder.Property(c => c.NumberPlate).IsRequired().HasMaxLength(20);
            builder.Property(c => c.IsAvailable).IsRequired().HasMaxLength(50);
            builder.Property(c => c.DailyRate).IsRequired().HasColumnType("decimal(18,2)");

            // Relationships
            builder.HasMany(c => c.Rentals)
                   .WithOne(r => r.Car)
                   .HasForeignKey(r => r.CarId);

            builder.HasMany(I=>I.Images)
                .WithOne(c=>c.Car)
                .HasForeignKey(c=>c.CarId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(c => c.Category)
                   .WithMany(cat => cat.Cars)
                   .HasForeignKey(c => c.CategoryId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
