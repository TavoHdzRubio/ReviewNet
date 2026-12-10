using Mantenimiento.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Mantenimiento.Infrastructure.Persistence.Configurations;

public class ProfilePermissionConfigurations : IEntityTypeConfiguration<ProfilePermission>
{
    public void Configure(EntityTypeBuilder<ProfilePermission> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedOnAdd();
        builder.Property(p => p.ProfileId).IsRequired();
        builder.Property(p => p.PermissionId).IsRequired();

        builder.HasIndex(p => new { p.ProfileId, p.PermissionId }).IsUnique();

        builder.HasOne(p => p.Profile)
            .WithMany(p => p.ProfilePermissions)
            .HasForeignKey(x => x.ProfileId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(p => p.Permission)
            .WithMany(p => p.ProfilePermissions)
            .HasForeignKey(p => p.PermissionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}