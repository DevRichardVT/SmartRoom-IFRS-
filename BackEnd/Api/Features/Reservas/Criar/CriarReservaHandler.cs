using Api.Common;
using Api.Features.Salas;
using CSharpFunctionalExtensions;
using FluentValidation;
using Npgsql;

namespace Api.Features.Reservas.Criar;

public sealed class CriarReservaHandler(IValidator<CriarReservaCommand> validator, ISalaRepository salas, IReservaRepository reservas, ICurrentUser usuario)
{
    public async Task<Result<int, Error>> Handle(CriarReservaCommand cmd, CancellationToken ct)
    {
        var validacao = await validator.ValidateAsync(cmd, ct);
        if (!validacao.IsValid) return validacao.ToError();

        var sala = await salas.ObterPorIdAsync(cmd.SalaId, ct);
        if (sala is null) return Error.NotFound("Sala não encontrada.");
        if (!sala.Ativa) return Error.Validation("Sala desativada não aceita reservas.");

        try { return await reservas.InserirAsync(cmd.SalaId, usuario.Id, cmd.Inicio.UtcDateTime, cmd.Fim.UtcDateTime, cmd.Finalidade.Trim(), ct); }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.ExclusionViolation)
        {
            return Error.Conflict("Sala já reservada nesse horário.");
        }
    }
}
