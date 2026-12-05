namespace ComercioWeb.Negocio.Interfaces.Services;

public sealed record UserPermissionData(
    System.Ulid UrlId,
    string NombreUsuario,
    string Correo,
    IReadOnlyCollection<UserPermissionItem> Permisos);
