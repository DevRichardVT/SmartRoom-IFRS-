using Api.Features.Salas.Models;
using Api.Features.Salas.Response;

namespace Api.Features.Abstractions;

public interface ISalaRepository
{
    Task<IReadOnlyList<SalaResponse>> ListarAsync(int? blocoId, TipoSala? tipo, CancellationToken cancellationToken);
    Task<SalaResponse?> ObterPorIdAsync(int id, CancellationToken cancellationToken);
    Task<int> InserirAsync(int blocoId, string nome, TipoSala tipo, int capacidade, CancellationToken cancellationToken);
    Task<bool> AtualizarAsync(int id, int blocoId, string nome, TipoSala tipo, int capacidade, bool ativa, CancellationToken cancellationToken);
    Task<bool> ExcluirAsync(int id, CancellationToken cancellationToken);
}