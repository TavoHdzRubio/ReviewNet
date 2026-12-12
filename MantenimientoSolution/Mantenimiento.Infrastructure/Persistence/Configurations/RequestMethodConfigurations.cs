using Mantenimiento.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Mantenimiento.Infrastructure.Persistence.Configurations;

public class RequestMethodConfigurations : IEntityTypeConfiguration<RequestMethod>
{
    public void Configure(EntityTypeBuilder<RequestMethod> builder)
    {
        builder.HasKey(m => m.Id);
        // Los ids son fijos porque los datos se siembran: la base no debe generarlos.
        builder.Property(m => m.Id).ValueGeneratedNever();
        builder.Property(m => m.Name).IsRequired().HasMaxLength(10);
        builder.HasIndex(m => m.Name).IsUnique();

        builder.HasData(
            new RequestMethod { Id = 1, Name = "GET" },
            new RequestMethod { Id = 2, Name = "POST" },
            new RequestMethod { Id = 3, Name = "PUT" },
            new RequestMethod { Id = 4, Name = "PATCH" },
            new RequestMethod { Id = 5, Name = "DELETE" }
        );
    }
}
