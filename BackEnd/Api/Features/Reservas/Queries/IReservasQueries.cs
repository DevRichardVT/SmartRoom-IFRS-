using Api.Common;
using Api.Features.Reservas.Response;
using CSharpFunctionalExtensions;

namespace Api.Features.Reservas.Queries;

public interface IReservasQueries
{
    Task<Result<IEnumerable<ReservaResponse>, Error>> ListarAsync(int? salaId, DateOnly? de, DateOnly? ate, CancellationToken cancellationToken);
    Task<IEnumerable<ReservaResponse>> ListarDoUsuarioAsync(int usuarioId, CancellationToken cancellationToken);
}
