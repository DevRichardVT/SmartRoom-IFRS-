using Api.Common;
using Api.Features.Abstractions;
using Api.Infrastructure.Repositories;
using CSharpFunctionalExtensions;
using Npgsql;

namespace Api.Features.Salas.Excluir;

public sealed class ExcluirSalaHandler(ISalaRepository salaRepository)
{
    public async Task<UnitResult<Error>> Handle(int id, CancellationToken cancellationToken)
    {
        try
        {
            return await salaRepository.ExcluirAsync(id, cancellationToken)
                ? UnitResult.Success<Error>()
                : Error.NotFound("Sala não encontrada.");
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            return Error.Conflict("Sala possui reservas. Desative-a em vez de excluir.");
        }
    }
}
