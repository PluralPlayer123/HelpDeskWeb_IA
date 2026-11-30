using ComercioWeb.Entidades;

namespace ComercioWeb.Datos.Seed;

public static class PrioridadSeed
{
    private static readonly DateTime FechaSemilla = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static IReadOnlyCollection<Prioridad> Values { get; } =
    [
        CreatePrioridad(1, "01ARZ3NDEKTSV4RRFFQ69G5FAV", "Baja", 1),
        CreatePrioridad(2, "01ARZ3NDEKTSV4RRFFQ69G5FAW", "Media", 2),
        CreatePrioridad(3, "01ARZ3NDEKTSV4RRFFQ69G5FAX", "Alta", 3),
        CreatePrioridad(4, "01ARZ3NDEKTSV4RRFFQ69G5FAY", "Crítica", 4)
    ];

    private static Prioridad CreatePrioridad(int id, string urlId, string nombre, int orden)
    {
        return new Prioridad
        {
            Id = id,
            UrlId = System.Ulid.Parse(urlId),
            Nombre = nombre,
            EstaActiva = true,
            Orden = orden,
            FechaCreacion = FechaSemilla,
            FechaModificacion = FechaSemilla,
            EstaEliminado = false
        };
    }
}
