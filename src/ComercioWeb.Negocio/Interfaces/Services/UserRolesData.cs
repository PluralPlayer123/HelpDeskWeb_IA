namespace ComercioWeb.Negocio.Interfaces.Services;

public sealed record UserRolesData(System.Ulid UrlId, string Email, string UserName, IReadOnlyCollection<string> Roles);
