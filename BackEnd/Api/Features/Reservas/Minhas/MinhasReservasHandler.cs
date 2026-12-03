using Api.Common;
using CSharpFunctionalExtensions;

namespace Api.Features.Reservas.Minhas;

public sealed class MinhasReservasHandler(IReservaRepository reservas, ICurrentUser usuario)
{
    public async Task<Result<IReadOnlyList<ReservaResponse>, Error>> Handle(CancellationToken ct) =>
        Result.Success<IReadOnlyList<ReservaResponse>, Error>(await reservas.ListarDoUsuarioAsync(usuario.Id, ct));
}
