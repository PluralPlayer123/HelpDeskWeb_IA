using Microsoft.AspNetCore.Authorization;

namespace ComercioWeb.Web.Security;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class TienePermisoAttribute : AuthorizeAttribute
{
    public const string PolicyPrefix = "Permiso:";

    public TienePermisoAttribute(string permiso)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(permiso);
        Policy = $"{PolicyPrefix}{permiso}";
    }
}
