using Api.Common;
using CSharpFunctionalExtensions;
using Npgsql;

namespace Api.Features.Salas.Excluir;

public sealed class ExcluirSalaHandler(ISalaRepository salas)
{
    public async Task<UnitResult<Error>> Handle(int id, CancellationToken ct)
    {
        try
        {
            return await salas.ExcluirAsync(id, ct)
                ? UnitResult.Success<Error>()
                : Error.NotFound("Sala não encontrada.");
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            return Error.Conflict("Sala possui reservas. Desative-a em vez de excluir.");
        }
    }
}
