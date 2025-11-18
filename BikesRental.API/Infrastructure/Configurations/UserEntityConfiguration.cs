using BikesRental.API.Features.Auth.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BikesRental.API.Infrastructure.Configurations;

public class UserEntityConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(user => user.Id);
        
        builder.Property(user => user.Login)
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(user => user.Login).IsUnique();
        
        builder.Property(user => user.CreatedAt)
            .HasColumnType("datetimeoffset(7)")
            .HasDefaultValueSql("getdate()")
            .IsRequired();
    }
}
