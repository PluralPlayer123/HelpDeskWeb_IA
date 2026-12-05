using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Interfaces.Services;

namespace ComercioWeb.Negocio.Interfaces.Repositories;

public interface IUsuarioRepository
{
    Task<Usuario?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<TicketRecipientData?> GetTicketRecipientByUrlIdAsync(
        System.Ulid urlId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<TicketRecipientData>> GetTicketRecipientsAsync(
        CancellationToken cancellationToken = default);

}