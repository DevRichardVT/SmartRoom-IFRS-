using Api.Common;
using CSharpFunctionalExtensions;
using FluentValidation;
using Npgsql;

namespace Api.Features.Salas.Atualizar;

public sealed class AtualizarSalaHandler(IValidator<AtualizarSalaCommand> validator, ISalaRepository salas)
{
    public async Task<UnitResult<Error>> Handle(AtualizarSalaCommand cmd, CancellationToken ct)
    {
        var validacao = await validator.ValidateAsync(cmd, ct);
        if (!validacao.IsValid) return validacao.ToError();

        try
        {
            return await salas.AtualizarAsync(cmd.Id, cmd.BlocoId, cmd.Nome.Trim(), cmd.Tipo, cmd.Capacidade, cmd.Ativa, ct)
                ? UnitResult.Success<Error>()
                : Error.NotFound("Sala não encontrada.");
        }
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
