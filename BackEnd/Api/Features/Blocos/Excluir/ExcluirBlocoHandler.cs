using Api.Common;
using CSharpFunctionalExtensions;
using Npgsql;

namespace Api.Features.Blocos.Excluir;

public sealed class ExcluirBlocoHandler(IBlocoRepository blocos)
{
    public async Task<UnitResult<Error>> Handle(int id, CancellationToken ct)
    {
        try
        {
            return await blocos.ExcluirAsync(id, ct)
                ? UnitResult.Success<Error>()
                : Error.NotFound("Bloco não encontrado.");
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            return Error.Conflict("Bloco possui salas e não pode ser excluído.");
        }
    }
}
