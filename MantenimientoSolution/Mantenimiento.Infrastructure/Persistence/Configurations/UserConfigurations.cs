using Mantenimiento.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Mantenimiento.Infrastructure.Persistence.Configurations;

public class UserConfigurations : IEntityTypeConfiguration<User>
{
    private static readonly DateTime SeedCreatedAt = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).ValueGeneratedOnAdd();
        builder.Property(u => u.Name).IsRequired().HasMaxLength(100);
        builder.Property(u => u.LastName).IsRequired().HasMaxLength(100);
        builder.Property(u => u.Email).IsRequired().HasMaxLength(100);
        builder.Property(u => u.Phone).HasMaxLength(20);
        builder.Property(u => u.Password).IsRequired().HasMaxLength(256);
        builder.Property(u => u.Active).IsRequired();
        builder.Property(u => u.CreatedAt).IsRequired();
        builder.Property(u => u.UpdatedAt).IsRequired(false);
        builder.Property(u => u.DeletedAt).IsRequired(false);

        builder.HasIndex(u => u.Email).IsUnique().HasFilter("[DeletedAt] IS NULL");

        builder.HasOne(x => x.Profile)
            .WithMany(x => x.Users)
            .HasForeignKey(x => x.ProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        // Seed an initial admin user
        // Hashed password should be generated using a secure hashing algorithm in a real application

        /*builder.HasData(
            new User
            {
                Id = 1,
                Name = "Gustavo",
                LastName = "Hernández",
                Email = "tavo.hdz@gmail.com",
                Phone = "1234567890",
                Password = "hashed_password_here", // Replace with a hashed password
                Active = true,
                CreatedAt = SeedCreatedAt,
                UpdatedAt = null
            }
        );*/
    }
}