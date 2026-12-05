namespace ComercioWeb.Entidades.Security;

public static class Permisos
{
    public const string RegistrarCuenta = "Cuenta.Registrarse";
    public const string IniciarSesion = "Cuenta.IniciarSesion";
    public const string CerrarSesion = "Cuenta.CerrarSesion";
    public const string CambiarContraseña = "Cuenta.CambiarContraseña";
    public const string RecuperarContraseña = "Cuenta.RecuperarContraseña";
    public const string CrearUsuario = "Usuarios.Crear";

    public static class Tickets
    {
        public const string Ver = "Tickets.Ver";
        public const string Crear = "Tickets.Crear";
        public const string Detalle = "Tickets.Detalle";
        public const string Editar = "Tickets.Editar";
        public const string Eliminar = "Tickets.Eliminar";
    }

    public static IReadOnlyCollection<PermisoDefinicion> Todos { get; } =
    [
        new(RegistrarCuenta, "Registrar una cuenta pública.", "Cuenta"),
        new(IniciarSesion, "Iniciar sesión.", "Cuenta"),
        new(CerrarSesion, "Cerrar la sesión.", "Cuenta"),
        new(CambiarContraseña, "Cambiar la contraseña.", "Cuenta"),
        new(RecuperarContraseña, "Recuperar la contraseña.", "Cuenta"),
        new(CrearUsuario, "Crear usuarios solicitantes y agentes.", "Usuarios"),
        new(Tickets.Ver, "Consultar tickets según el alcance del usuario.", "Tickets"),
        new(Tickets.Crear, "Crear tickets.", "Tickets"),
        new(Tickets.Detalle, "Consultar detalles de tickets autorizados.", "Tickets"),
        new(Tickets.Editar, "Editar tickets.", "Tickets"),
        new(Tickets.Eliminar, "Eliminar tickets.", "Tickets")
    ];
}

public sealed record PermisoDefinicion(string Nombre, string Descripcion, string Modulo);
