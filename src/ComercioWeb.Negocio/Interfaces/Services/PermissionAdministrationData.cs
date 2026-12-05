namespace ComercioWeb.Negocio.Interfaces.Services;

public sealed record PermissionAdministrationData(
    IReadOnlyCollection<PermissionCatalogItem> Permisos,
    IReadOnlyCollection<RolePermissionData> Roles,
    UserPermissionData? Usuario);
