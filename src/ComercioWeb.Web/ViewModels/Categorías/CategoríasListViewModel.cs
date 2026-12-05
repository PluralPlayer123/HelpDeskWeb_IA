using ComercioWeb.Negocio.Interfaces.Services;

namespace ComercioWeb.Web.ViewModels.Categorías;

public sealed class CategoríasListViewModel
{
    public IReadOnlyCollection<CategoríaData> Categorías { get; set; } = [];

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    public int TotalCount { get; set; }

    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);

    public string? Search { get; set; }

    public bool? EstaActiva { get; set; }

    public string? Error { get; set; }
}
