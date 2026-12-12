using Mantenimiento.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Mantenimiento.Infrastructure.Persistence.Configurations;

public class PermissionConfigurations : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedOnAdd();
        builder.Property(p => p.Name).IsRequired().HasMaxLength(100);
        builder.Property(p => p.Description).HasMaxLength(250);
        builder.Property(p => p.Route).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Key).IsRequired().HasMaxLength(100);
        builder.Property(p => p.IsSystem).IsRequired().HasDefaultValue(false);

        // La base genera RowVersion; EF lo incluye en los UPDATE para detectar cambios simultáneos.
        builder.Property(p => p.RowVersion).IsRowVersion();

        // Los índices solo cubren permisos no borrados: un permiso borrado libera su nombre, su clave y su ruta.
        builder.HasIndex(p => p.Key).IsUnique().HasFilter("[DeletedAt] IS NULL");
        builder.HasIndex(p => new { p.ModuleId, p.Name }).IsUnique().HasFilter("[DeletedAt] IS NULL");
        builder.HasIndex(p => new { p.MethodId, p.Route }).IsUnique().HasFilter("[DeletedAt] IS NULL");

        builder.HasOne(p => p.Module)
            .WithMany(m => m.Permissions)
            .HasForeignKey(p => p.ModuleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Method)
            .WithMany(m => m.Permissions)
            .HasForeignKey(p => p.MethodId)
            .OnDelete(DeleteBehavior.Restrict);

        // Auditoría: sin propiedad de navegación, solo la clave foránea al usuario.
        builder.HasOne<User>().WithMany().HasForeignKey(p => p.CreatedBy).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<User>().WithMany().HasForeignKey(p => p.UpdatedBy).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<User>().WithMany().HasForeignKey(p => p.DeletedBy).OnDelete(DeleteBehavior.Restrict);
    }
}
