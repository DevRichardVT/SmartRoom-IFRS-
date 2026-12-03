using Api.Common;
using Api.Features.Abstractions;
using CSharpFunctionalExtensions;

namespace Api.Features.Reservas.Cancelar;

public sealed class CancelarReservaHandler(IReservaRepository reservaRepository, ICurrentUser usuario)
{
    public async Task<UnitResult<Error>> Handle(int id, CancellationToken cancellationToken)
    {
        var reserva = await reservaRepository.ObterPorIdAsync(id, cancellationToken);
        if (reserva is null) return Error.NotFound("Reserva não encontrada.");
        if (!usuario.IsAdmin && reserva.UsuarioId != usuario.Id) return Error.Forbidden("Você só pode alterar suas próprias reservas.");
        if (reserva.Inicio <= DateTimeOffset.UtcNow) return Error.Validation("Reserva já iniciada ou encerrada não pode ser alterada.");

        return await reservaRepository.ExcluirAsync(id, cancellationToken) ? UnitResult.Success<Error>() : Error.NotFound("Reserva não encontrada.");
    }
}
