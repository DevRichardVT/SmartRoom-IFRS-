using Api.Common;
using Api.Features.Abstractions;
using CSharpFunctionalExtensions;
using FluentValidation;
using MediatR;
using Npgsql;

namespace Api.Features.Salas.Atualizar;

public sealed class AtualizarSalaHandler(IValidator<AtualizarSalaCommand> validator, ISalaRepository salaRepository) : IRequestHandler<AtualizarSalaCommand, UnitResult<Error>>
{
    public async Task<UnitResult<Error>> Handle(AtualizarSalaCommand request, CancellationToken cancellationToken)
    {
        var validacao = await validator.ValidateAsync(request, cancellationToken);
        if (!validacao.IsValid)
            return validacao.ToError();

        try
        {
            return await salaRepository.AtualizarAsync(request.Id, request.BlocoId, request.Nome.Trim(), request.Tipo, request.Capacidade, request.Ativa, cancellationToken)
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
