using Api.Common;
using Api.Features.Salas;
using CSharpFunctionalExtensions;
using FluentValidation;
using Npgsql;

namespace Api.Features.Reservas.Atualizar;

public sealed class AtualizarReservaHandler(IValidator<AtualizarReservaCommand> validator, IReservaRepository reservas, ISalaRepository salas, ICurrentUser usuario)
{
    public async Task<UnitResult<Error>> Handle(AtualizarReservaCommand cmd, CancellationToken ct)
    {
        var validacao = await validator.ValidateAsync(cmd, ct);
        if (!validacao.IsValid) return validacao.ToError();

        var reserva = await reservas.ObterPorIdAsync(cmd.Id, ct);
        if (reserva is null) return Error.NotFound("Reserva não encontrada.");
        if (!usuario.IsAdmin && reserva.UsuarioId != usuario.Id) return Error.Forbidden("Você só pode alterar suas próprias reservas.");
        if (reserva.Inicio <= DateTimeOffset.UtcNow) return Error.Validation("Reserva já iniciada ou encerrada não pode ser alterada.");

        if (cmd.SalaId != reserva.SalaId)
        {
            var sala = await salas.ObterPorIdAsync(cmd.SalaId, ct);
            if (sala is null) return Error.NotFound("Sala não encontrada.");
            if (!sala.Ativa) return Error.Validation("Sala desativada não aceita reservas.");
        }

        try
        {
            return await reservas.AtualizarAsync(cmd.Id, cmd.SalaId, cmd.Inicio.UtcDateTime, cmd.Fim.UtcDateTime, cmd.Finalidade.Trim(), ct)
                ? UnitResult.Success<Error>()
                : Error.NotFound("Reserva não encontrada.");
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.ExclusionViolation)
        {
            return Error.Conflict("Sala já reservada nesse horário.");
        }
    }
}
