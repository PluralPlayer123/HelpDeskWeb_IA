using ComercioWeb.Negocio.Common;
using ComercioWeb.Negocio.Interfaces.Repositories;
using ComercioWeb.Negocio.Interfaces.Services;

namespace ComercioWeb.Negocio.Services;

public sealed class TicketOptionsService(IUsuarioRepository usuarioRepository) : ITicketOptionsService
{
    public async Task<Result<IReadOnlyCollection<TicketRecipientData>>> GetRecipientsAsync(
        CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<TicketRecipientData> destinatarios =
            await usuarioRepository.GetTicketRecipientsAsync(cancellationToken);
        return Result<IReadOnlyCollection<TicketRecipientData>>.Exito(destinatarios);
    }
}
