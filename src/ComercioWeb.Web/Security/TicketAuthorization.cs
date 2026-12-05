using System.Security.Claims;
using ComercioWeb.Negocio.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;

namespace ComercioWeb.Web.Security;

public sealed class TicketAuthorization(ITicketService ticketService)
    : AuthorizationHandler<TicketAuthorization.AccessRequirement, TicketAuthorization.TicketResource>
{
    public const string AdministratorRole = "Administrador";
    public static AccessRequirement Requirement { get; } = new();

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        AccessRequirement requirement,
        TicketResource resource)
    {
        if (context.User.IsInRole(AdministratorRole))
        {
            context.Succeed(requirement);
            return;
        }

        string? usuarioId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (int.TryParse(usuarioId, out int solicitanteId))
        {
            var resultado = await ticketService.GetDetailsAsync(
                resource.UrlId,
                solicitanteId,
                esAdministrador: false);
            if (resultado.EsExito)
            {
                context.Succeed(requirement);
            }
        }
    }

    public sealed record AccessRequirement : IAuthorizationRequirement;

    public sealed record TicketResource(System.Ulid UrlId);
}
