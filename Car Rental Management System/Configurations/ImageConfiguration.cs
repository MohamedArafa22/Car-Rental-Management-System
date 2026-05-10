using Car_Rental_Management_System.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Car_Rental_Management_System.Configurations
{
    public class ImageConfiguration:IEntityTypeConfiguration<Image>
    {
        public void Configure(EntityTypeBuilder<Image> builder)
        {
            builder.HasKey(i => i.Id);
            builder.Property(i => i.ImageUrl).IsRequired().HasMaxLength(200);

            // Relationships
            builder.HasOne(i => i.Car)
                   .WithMany(c => c.Images)
                   .HasForeignKey(i => i.CarId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
    
}

