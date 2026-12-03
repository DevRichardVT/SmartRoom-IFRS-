using Api.Common;
using Api.Features.Abstractions;
using Api.Features.Salas.Response;
using CSharpFunctionalExtensions;

namespace Api.Features.Salas.ObterPorId;

public sealed class ObterSalaHandler(ISalaRepository salaRepository)
{
    public async Task<Result<SalaResponse, Error>> Handle(int id, CancellationToken cancellationToken) =>
        await salaRepository.ObterPorIdAsync(id, cancellationToken) is { } sala ? sala : Error.NotFound("Sala não encontrada.");
}
