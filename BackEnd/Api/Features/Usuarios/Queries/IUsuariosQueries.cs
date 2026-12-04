using Api.Features.Usuarios.Response;

namespace Api.Features.Usuarios.Queries;

public interface IUsuariosQueries
{
    Task<IEnumerable<UsuarioResponse>> ListarAsync(CancellationToken cancellationToken);
}
