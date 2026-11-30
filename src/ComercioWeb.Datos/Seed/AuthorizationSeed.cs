namespace ComercioWeb.Datos.Seed;

public static class AuthorizationSeed
{
    public static IReadOnlyCollection<string> Roles { get; } =
    [
        "Solicitante",
        "Agente",
        "Administrador"
    ];
}
