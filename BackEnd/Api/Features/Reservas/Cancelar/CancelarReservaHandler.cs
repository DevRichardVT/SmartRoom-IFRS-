using Api.Common;
using CSharpFunctionalExtensions;

namespace Api.Features.Reservas.Cancelar;

public sealed class CancelarReservaHandler(IReservaRepository reservas, ICurrentUser usuario)
{
    public async Task<UnitResult<Error>> Handle(int id, CancellationToken ct)
    {
        var reserva = await reservas.ObterPorIdAsync(id, ct);
        if (reserva is null) return Error.NotFound("Reserva não encontrada.");
        if (!usuario.IsAdmin && reserva.UsuarioId != usuario.Id) return Error.Forbidden("Você só pode alterar suas próprias reservas.");
        if (reserva.Inicio <= DateTimeOffset.UtcNow) return Error.Validation("Reserva já iniciada ou encerrada não pode ser alterada.");

        return await reservas.ExcluirAsync(id, ct) ? UnitResult.Success<Error>() : Error.NotFound("Reserva não encontrada.");
    }
}
