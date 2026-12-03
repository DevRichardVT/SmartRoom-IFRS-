using Api.Common;
using Api.Features.Abstractions;
using CSharpFunctionalExtensions;
using FluentValidation;
using Npgsql;

namespace Api.Features.Reservas.Atualizar;

public sealed class AtualizarReservaHandler(IValidator<AtualizarReservaCommand> validator, IReservaRepository reservaRepository, ISalaRepository salaRepository, ICurrentUser usuario)
{
    public async Task<UnitResult<Error>> Handle(AtualizarReservaCommand command, CancellationToken cancellationToken)
    {
        var validacao = await validator.ValidateAsync(command, cancellationToken);
        if (!validacao.IsValid) return validacao.ToError();

        var reserva = await reservaRepository.ObterPorIdAsync(command.Id, cancellationToken);
        if (reserva is null) return Error.NotFound("Reserva não encontrada.");
        if (!usuario.IsAdmin && reserva.UsuarioId != usuario.Id) return Error.Forbidden("Você só pode alterar suas próprias reservas.");
        if (reserva.Inicio <= DateTimeOffset.UtcNow) return Error.Validation("Reserva já iniciada ou encerrada não pode ser alterada.");

        if (command.SalaId != reserva.SalaId)
        {
            var sala = await salaRepository.ObterPorIdAsync(command.SalaId, cancellationToken);
            if (sala is null) return Error.NotFound("Sala não encontrada.");
            if (!sala.Ativa) return Error.Validation("Sala desativada não aceita reservas.");
        }

        try
        {
            return await reservaRepository.AtualizarAsync(command.Id, command.SalaId, command.Inicio.UtcDateTime, command.Fim.UtcDateTime, command.Finalidade.Trim(), cancellationToken)
                ? UnitResult.Success<Error>()
                : Error.NotFound("Reserva não encontrada.");
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.ExclusionViolation)
        {
            return Error.Conflict("Sala já reservada nesse horário.");
        }
    }
}