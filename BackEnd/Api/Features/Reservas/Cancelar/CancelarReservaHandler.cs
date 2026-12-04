using Api.Common;
using Api.Features.Abstractions;
using CSharpFunctionalExtensions;
using MediatR;

namespace Api.Features.Reservas.Cancelar;

public sealed class CancelarReservaHandler(IReservaRepository reservaRepository, ICurrentUser usuario) : IRequestHandler<CancelarReservaCommand, UnitResult<Error>>
{
    public async Task<UnitResult<Error>> Handle(CancelarReservaCommand request, CancellationToken cancellationToken)
    {
        var reserva = await reservaRepository.ObterPorIdAsync(request.Id, cancellationToken);
        if (reserva is null)
            return Error.NotFound("Reserva não encontrada.");
        if (!usuario.IsAdmin && reserva.UsuarioId != usuario.Id)
            return Error.Forbidden("Você só pode alterar suas próprias reservas.");
        if (reserva.Inicio <= DateTimeOffset.UtcNow)
            return Error.Validation("Reserva já iniciada ou encerrada não pode ser alterada.");

        return await reservaRepository.ExcluirAsync(request.Id, cancellationToken)
            ? UnitResult.Success<Error>()
            : Error.NotFound("Reserva não encontrada.");
    }
}
