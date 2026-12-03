using Api.Common;
using Api.Features.Abstractions;
using CSharpFunctionalExtensions;
using FluentValidation;
using Npgsql;

namespace Api.Features.Salas.Criar;

public sealed class CriarSalaHandler(IValidator<CriarSalaCommand> validator, ISalaRepository salas)
{
    public async Task<Result<int, Error>> Handle(CriarSalaCommand command, CancellationToken cancellationToken)
    {
        var validacao = await validator.ValidateAsync(command, cancellationToken);
        if (!validacao.IsValid) return validacao.ToError();

        try { return await salas.InserirAsync(command.BlocoId, command.Nome.Trim(), command.Tipo, command.Capacidade, cancellationToken); }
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
