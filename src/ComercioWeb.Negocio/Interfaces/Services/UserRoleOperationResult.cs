namespace ComercioWeb.Negocio.Interfaces.Services;

public sealed record UserRoleOperationResult(bool EsExito, string? Error, string Mensaje);
