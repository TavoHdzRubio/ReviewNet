namespace Mantenimiento.Domain.Entities;

public class Permission
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    // Solo la plantilla de la ruta (p. ej. /api/modules/{id}); el método HTTP está en MethodId.
    public string Route { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public bool Active { get; set; } = true;

    // Permiso protegido: no se borra, no se desactiva y no cambia Key, Route, método ni módulo.
    // Solo lo fijan los datos iniciales; la API nunca lo modifica.
    public bool IsSystem { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DeletedAt { get; set; }

    // Ids de usuario. Quedan nulos hasta que exista la autenticación.
    public int? CreatedBy { get; set; }
    public int? UpdatedBy { get; set; }
    public int? DeletedBy { get; set; }

    // Token de concurrencia que genera la base de datos. No se expone en la API.
    // Sin valor inicial a propósito: si el código lo asignara, EF intentaría insertarlo.
    public byte[] RowVersion { get; set; } = null!;

    public int ModuleId { get; set; }
    public Module Module { get; set; } = null!;
    public int MethodId { get; set; }
    public RequestMethod Method { get; set; } = null!;
    public ICollection<ProfilePermission> ProfilePermissions { get; set; } = new List<ProfilePermission>();
}
