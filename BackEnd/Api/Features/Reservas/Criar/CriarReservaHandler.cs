using Api.Common;
using Api.Features.Abstractions;
using CSharpFunctionalExtensions;
using FluentValidation;
using Npgsql;

namespace Api.Features.Reservas.Criar;

public sealed class CriarReservaHandler(IValidator<CriarReservaCommand> validator, ISalaRepository salas, IReservaRepository reservas, ICurrentUser usuario)
{
    public async Task<Result<int, Error>> Handle(CriarReservaCommand command, CancellationToken cancellationToken)
    {
        var validacao = await validator.ValidateAsync(command, cancellationToken);
        if (!validacao.IsValid) return validacao.ToError();

        var sala = await salas.ObterPorIdAsync(command.SalaId, cancellationToken);
        if (sala is null) return Error.NotFound("Sala não encontrada.");
        if (!sala.Ativa) return Error.Validation("Sala desativada não aceita reservas.");

        try { return await reservas.InserirAsync(command.SalaId, usuario.Id, command.Inicio.UtcDateTime, command.Fim.UtcDateTime, command.Finalidade.Trim(), cancellationToken); }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.ExclusionViolation)
        {
            return Error.Conflict("Sala já reservada nesse horário.");
        }
    }
}
