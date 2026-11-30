using ComercioWeb.Datos.Context;
using ComercioWeb.Entidades;
using ComercioWeb.Negocio.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ComercioWeb.Datos.Repositories;

public sealed class UsuarioRepository(ComercioWebDbContext context) : IUsuarioRepository
{
    public Task<Usuario?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return context.Users.SingleOrDefaultAsync(
            usuario => usuario.Id == id,
            cancellationToken);
    }
}
