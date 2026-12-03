using Api.Common;
using CSharpFunctionalExtensions;

namespace Api.Features.Salas.Listar;

public sealed class ListarSalasHandler(ISalaRepository salas)
{
    public async Task<Result<IReadOnlyList<SalaResponse>, Error>> Handle(int? blocoId, TipoSala? tipo, CancellationToken ct) =>
        Result.Success<IReadOnlyList<SalaResponse>, Error>(await salas.ListarAsync(blocoId, tipo, ct));
}
