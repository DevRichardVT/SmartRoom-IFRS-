using Api.Common;
using Api.Features.Abstractions;
using CSharpFunctionalExtensions;
using FluentValidation;
using Npgsql;

namespace Api.Features.Salas.Atualizar;

public sealed class AtualizarSalaHandler(IValidator<AtualizarSalaCommand> validator, ISalaRepository salas)
{
    public async Task<UnitResult<Error>> Handle(AtualizarSalaCommand command, CancellationToken cancellationToken)
    {
        var validacao = await validator.ValidateAsync(command, cancellationToken);
        if (!validacao.IsValid) return validacao.ToError();

        try
        {
            return await salas.AtualizarAsync(command.Id, command.BlocoId, command.Nome.Trim(), command.Tipo, command.Capacidade, command.Ativa, cancellationToken)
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
