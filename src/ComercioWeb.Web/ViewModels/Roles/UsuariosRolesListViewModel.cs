using ComercioWeb.Negocio.Interfaces.Services;

namespace ComercioWeb.Web.ViewModels.Roles;

public sealed class UsuariosRolesListViewModel
{
    public IReadOnlyCollection<AdministrationUserData> Usuarios { get; set; } = [];

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    public int TotalCount { get; set; }

    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);

    public string? Search { get; set; }
}
