using System.Security.Claims;
using ComercioWeb.Negocio.Interfaces.Services;
using Microsoft.AspNetCore.Http;

namespace ComercioWeb.Web.Security;

public sealed class UsuarioActual(IHttpContextAccessor httpContextAccessor) : IUsuarioActual
{
    public int? UsuarioId
    {
        get
        {
            string? valor = httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(valor, out int usuarioId) ? usuarioId : null;
        }
    }
}
