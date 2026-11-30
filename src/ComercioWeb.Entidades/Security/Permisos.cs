namespace ComercioWeb.Entidades.Security;

public static class Permisos
{
    public const string RegistrarCuenta = "Cuenta.Registrarse";
    public const string IniciarSesion = "Cuenta.IniciarSesion";
    public const string CerrarSesion = "Cuenta.CerrarSesion";
    public const string CambiarContraseña = "Cuenta.CambiarContraseña";
    public const string RecuperarContraseña = "Cuenta.RecuperarContraseña";

    public static IReadOnlyCollection<PermisoDefinicion> Todos { get; } =
    [
        new(RegistrarCuenta, "Registrar una cuenta pública.", "Cuenta"),
        new(IniciarSesion, "Iniciar sesión.", "Cuenta"),
        new(CerrarSesion, "Cerrar la sesión.", "Cuenta"),
        new(CambiarContraseña, "Cambiar la contraseña.", "Cuenta"),
        new(RecuperarContraseña, "Recuperar la contraseña.", "Cuenta")
    ];
}

public sealed record PermisoDefinicion(string Nombre, string Descripcion, string Modulo);
