using Mantenimiento.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Application.UnitTests;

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
    public AppDbContext CreateContext() => new(_options);

    public void Dispose() => _connection.Dispose();
}
