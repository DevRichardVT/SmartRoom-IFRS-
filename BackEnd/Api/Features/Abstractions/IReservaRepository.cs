using Api.Features.Reservas.Response;

namespace Api.Features.Abstractions;

public interface IReservaRepository
{
    Task<IReadOnlyList<ReservaResponse>> ListarAsync(int? salaId, DateTime deUtc, DateTime ateUtc, CancellationToken cancellationToken);
    Task<IReadOnlyList<ReservaResponse>> ListarDoUsuarioAsync(int usuarioId, CancellationToken cancellationToken);
    Task<int> InserirAsync(int salaId, int usuarioId, DateTime inicioUtc, DateTime fimUtc, string finalidade, CancellationToken cancellationToken);
    Task<ReservaResponse?> ObterPorIdAsync(int id, CancellationToken cancellationToken);
    Task<bool> AtualizarAsync(int id, int salaId, DateTime inicioUtc, DateTime fimUtc, string finalidade, CancellationToken cancellationToken);
    Task<bool> ExcluirAsync(int id, CancellationToken cancellationToken);
}