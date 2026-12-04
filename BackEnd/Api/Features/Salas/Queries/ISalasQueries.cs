using Api.Features.Salas.Models;
using Api.Features.Salas.Response;

namespace Api.Features.Salas.Queries;

public interface ISalasQueries
{
    Task<IEnumerable<SalaResponse>> ListarAsync(int? blocoId, TipoSala? tipo, CancellationToken cancellationToken);
    Task<SalaResponse?> ObterPorIdAsync(int id, CancellationToken cancellationToken);
}
