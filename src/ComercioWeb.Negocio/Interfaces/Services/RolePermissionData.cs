namespace ComercioWeb.Negocio.Interfaces.Services;

public sealed record RolePermissionData(string Nombre, IReadOnlyCollection<PermissionCatalogItem> Permisos);
