using Mantenimiento.Domain.Entities;
using Mantenimiento.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Application.UnitTests;

// SQL Server genera RowVersion solo; SQLite no. Este contexto le pide a SQLite un valor aleatorio al insertar,
// para que la columna obligatoria no falle. Por eso la colisión de concurrencia no se puede probar en SQLite.
internal sealed class SqliteAppDbContext(DbContextOptions<AppDbContext> options) : AppDbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Permission>()
            .Property(p => p.RowVersion)
            .ValueGeneratedOnAdd()
            .HasDefaultValueSql("(randomblob(8))");
    }
}

// Base SQLite en memoria: vive mientras la conexión esté abierta, así que cada instancia es independiente.
public sealed class TestDatabase : IDisposable
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private readonly DbContextOptions<AppDbContext> _options;

    public TestDatabase()
    {
        _connection.Open();
        _options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        // Crea las tablas desde el modelo (no desde las migraciones), con sus datos semilla.
        using var context = CreateContext();
        context.Database.EnsureCreated();
    }

    // Usa un contexto distinto para preparar, ejecutar y comprobar: así no se leen objetos ya en memoria.
    public AppDbContext CreateContext() => new SqliteAppDbContext(_options);

    public void Dispose() => _connection.Dispose();
}
