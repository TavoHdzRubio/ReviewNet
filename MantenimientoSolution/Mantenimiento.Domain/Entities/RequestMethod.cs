namespace Mantenimiento.Domain.Entities;

// Catálogo fijo de métodos de petición (GET, POST, ...). Se siembra con la base y no se administra.
public class RequestMethod
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ICollection<Permission> Permissions { get; set; } = new List<Permission>();
}
