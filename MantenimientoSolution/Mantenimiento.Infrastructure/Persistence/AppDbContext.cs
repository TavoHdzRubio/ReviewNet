namespace Mantenimiento.Infrastructure.Persistence;

using Mantenimiento.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Mantenimiento.Application.Interfaces;

public class AppDbContext : DbContext, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<MaintenanceOrderStatus> MaintenanceOrderStatus { get; set; } = null!;
    public DbSet<MaintenanceOrderTypes> MaintenanceOrderTypes { get; set; } = null!;
    public DbSet<Equipment> Equipment { get; set; } = null!;
    public DbSet<MaintenanceOrder> MaintenanceOrder { get; set; } = null!;
    
    public DbSet<User> User { get; set; } = null!;
    public DbSet<Profile> Profile { get; set; } = null!;
    public DbSet<Module> Module { get; set; } = null!;
    public DbSet<Permission> Permission { get; set; } = null!;
    public DbSet<RequestMethod> RequestMethod { get; set; } = null!;
    public DbSet<ProfilePermission> ProfilePermission { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}

