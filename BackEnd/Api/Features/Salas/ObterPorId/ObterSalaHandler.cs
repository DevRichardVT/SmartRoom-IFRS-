using Api.Common;
using CSharpFunctionalExtensions;

namespace Api.Features.Salas.ObterPorId;

public sealed class ObterSalaHandler(ISalaRepository salas)
{
    public async Task<Result<SalaResponse, Error>> Handle(int id, CancellationToken ct) =>
        await salas.ObterPorIdAsync(id, ct) is { } sala ? sala : Error.NotFound("Sala não encontrada.");
}
