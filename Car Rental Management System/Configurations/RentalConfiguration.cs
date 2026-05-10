using Car_Rental_Management_System.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Car_Rental_Management_System.Configurations
{
    public class RentalConfiguration : IEntityTypeConfiguration<Rental>
    {
        public void Configure(EntityTypeBuilder<Rental> builder)
        {
            builder.HasKey(r => r.Id);
            builder.Property(r => r.RentDate).IsRequired();
            builder.Property(r => r.ReturnDate).IsRequired();
            builder.Property(r => r.TotalAmount).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(r => r.Status).IsRequired().HasMaxLength(50);
            builder.HasCheckConstraint("CK_Rental_Dates", "[ReturnDate] >= [RentDate]");



            // Relationships
            builder.HasOne(r => r.User)
                   .WithMany(u => u.Rentals)
                   .HasForeignKey(r => r.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(r => r.Car)
                   .WithMany(c => c.Rentals)
                   .HasForeignKey(r => r.CarId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
