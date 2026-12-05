namespace ComercioWeb.Web.ViewModels.Prioridades;

public sealed class PrioridadesListViewModel
{
    public IReadOnlyCollection<PrioridadViewModel> Prioridades { get; set; } = [];

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    public int TotalCount { get; set; }

    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);

    public bool? EstaActiva { get; set; }

    public string? Error { get; set; }
}
