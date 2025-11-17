using BikesRental.API.Features.Bikes.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BikesRental.API.Infrastructure.Configurations;

public class BikeEntityConfiguration : IEntityTypeConfiguration<Bike>
{
    public void Configure(EntityTypeBuilder<Bike> builder)
    {
        builder.HasKey(bike => bike.Id);
        
        builder.Property(bike => bike.Model)
            .HasMaxLength(32)
            .IsRequired();
        
        builder.Property(bike => bike.IsAvailable)
            .IsRequired();
        
        builder.Property(bike => bike.LastMaintenanceDate)
            .HasColumnType("datetimeoffset(7)")
            .IsRequired(false);
        
        builder.Property(bike => bike.CreatedAt)
            .HasColumnType("datetimeoffset(7)")
            .HasDefaultValueSql("getdate()")
            .IsRequired();
    }
}
