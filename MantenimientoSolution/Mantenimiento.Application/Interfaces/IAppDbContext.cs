namespace Mantenimiento.Application.Interfaces;

using Mantenimiento.Domain.Entities;
using Microsoft.EntityFrameworkCore;

public interface IAppDbContext
{
    DbSet<MaintenanceOrderStatus> MaintenanceOrderStatus { get; }
    DbSet<MaintenanceOrderTypes> MaintenanceOrderTypes { get; }
    DbSet<Equipment> Equipment { get; }
    DbSet<MaintenanceOrder> MaintenanceOrder { get; }
    
    DbSet<User> User { get; }
    DbSet<Profile> Profile { get; }
    DbSet<Module> Module { get; }
    DbSet<Permission> Permission { get; }
    DbSet<RequestMethod> RequestMethod { get; }
    DbSet<ProfilePermission> ProfilePermission { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}