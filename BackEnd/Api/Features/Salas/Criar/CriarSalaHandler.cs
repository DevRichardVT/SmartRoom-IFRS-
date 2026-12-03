using Api.Common;
using CSharpFunctionalExtensions;
using FluentValidation;
using Npgsql;

namespace Api.Features.Salas.Criar;

public sealed class CriarSalaHandler(IValidator<CriarSalaCommand> validator, ISalaRepository salas)
{
    public async Task<Result<int, Error>> Handle(CriarSalaCommand cmd, CancellationToken ct)
    {
        var validacao = await validator.ValidateAsync(cmd, ct);
        if (!validacao.IsValid) return validacao.ToError();

        try { return await salas.InserirAsync(cmd.BlocoId, cmd.Nome.Trim(), cmd.Tipo, cmd.Capacidade, ct); }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            return Error.NotFound("Bloco não encontrado.");
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return Error.Conflict("Já existe uma sala com esse nome neste bloco.");
        }
    }
}
