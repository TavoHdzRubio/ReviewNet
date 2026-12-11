using Mantenimiento.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Mantenimiento.Infrastructure.Persistence.Configurations;

public class ModuleConfigurations : IEntityTypeConfiguration<Module>
{
    public void Configure(EntityTypeBuilder<Module> builder)
    {
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).ValueGeneratedOnAdd();
        builder.Property(u => u.Name).IsRequired().HasMaxLength(100);
        builder.Property(u => u.Description).HasMaxLength(250);
        builder.Property(u => u.Active).IsRequired();
        builder.Property(u => u.CreatedAt).IsRequired();
        builder.Property(u => u.UpdatedAt).IsRequired(false);
        builder.Property(u => u.DeletedAt).IsRequired(false);

        // El nombre solo es único entre módulos no borrados.
        builder.HasIndex(u => u.Name).IsUnique().HasFilter("[DeletedAt] IS NULL");
    }
}