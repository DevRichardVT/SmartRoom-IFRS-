using Api.Common;
using Api.Features.Abstractions;
using Api.Features.Salas.Models;
using Api.Features.Salas.Response;
using CSharpFunctionalExtensions;

namespace Api.Features.Salas.Listar;

public sealed class ListarSalasHandler(ISalaRepository salas)
{
    public async Task<Result<IReadOnlyList<SalaResponse>, Error>> Handle(int? blocoId, TipoSala? tipo, CancellationToken cancellationToken) =>
        Result.Success<IReadOnlyList<SalaResponse>, Error>(await salas.ListarAsync(blocoId, tipo, cancellationToken));
}
