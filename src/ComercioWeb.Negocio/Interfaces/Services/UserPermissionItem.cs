namespace ComercioWeb.Negocio.Interfaces.Services;

public sealed record UserPermissionItem(
    string Nombre,
    string Descripcion,
    string Modulo,
    bool EsDirecto,
    IReadOnlyCollection<string> Roles);
