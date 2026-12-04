using Api.Common;
using Api.Features.Abstractions;
using CSharpFunctionalExtensions;
using FluentValidation;
using MediatR;
using Npgsql;

namespace Api.Features.Reservas.Criar;

public sealed class CriarReservaHandler(IValidator<CriarReservaCommand> validator, ISalaRepository salaRepository, IReservaRepository reservaRepository, ICurrentUser usuario) : IRequestHandler<CriarReservaCommand, Result<int, Error>>
{
    public async Task<Result<int, Error>> Handle(CriarReservaCommand request, CancellationToken cancellationToken)
    {
        var validacao = await validator.ValidateAsync(request, cancellationToken);
        if (!validacao.IsValid)
            return validacao.ToError();

        var sala = await salaRepository.ObterPorIdAsync(request.SalaId, cancellationToken);
        if (sala is null)
            return Error.NotFound("Sala não encontrada.");
        if (!sala.Ativa)
            return Error.Validation("Sala desativada não aceita reservas.");

        try
        {
            return await reservaRepository.InserirAsync(request.SalaId, usuario.Id, request.Inicio.UtcDateTime, request.Fim.UtcDateTime, request.Finalidade.Trim(), cancellationToken);
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.ExclusionViolation)
        {
            return Error.Conflict("Sala já reservada nesse horário.");
        }
    }
}
