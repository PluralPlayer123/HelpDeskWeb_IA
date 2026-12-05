namespace ComercioWeb.Negocio.Interfaces.Services;

public sealed record UsersAdministrationQuery(int PageNumber = 1, string? Search = null);
