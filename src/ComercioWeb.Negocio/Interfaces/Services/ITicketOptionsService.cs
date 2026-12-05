using ComercioWeb.Negocio.Common;

namespace ComercioWeb.Negocio.Interfaces.Services;

public interface ITicketOptionsService
{
    Task<Result<IReadOnlyCollection<TicketRecipientData>>> GetRecipientsAsync(
        CancellationToken cancellationToken = default);
}
