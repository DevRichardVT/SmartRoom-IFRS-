using Api.Common;
using Api.Features.Abstractions;
using Api.Features.Reservas.Response;
using CSharpFunctionalExtensions;

namespace Api.Features.Reservas.Minhas;

public sealed class MinhasReservasHandler(IReservaRepository reservas, ICurrentUser usuario)
{
    public async Task<Result<IReadOnlyList<ReservaResponse>, Error>> Handle(CancellationToken cancellationToken) =>
        Result.Success<IReadOnlyList<ReservaResponse>, Error>(await reservas.ListarDoUsuarioAsync(usuario.Id, cancellationToken));
}
