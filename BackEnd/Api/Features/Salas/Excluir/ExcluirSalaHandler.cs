using Api.Common;
using Api.Features.Abstractions;
using CSharpFunctionalExtensions;
using MediatR;
using Npgsql;

namespace Api.Features.Salas.Excluir;

public sealed class ExcluirSalaHandler(ISalaRepository salaRepository) : IRequestHandler<ExcluirSalaCommand, UnitResult<Error>>
{
    public async Task<UnitResult<Error>> Handle(ExcluirSalaCommand request, CancellationToken cancellationToken)
    {
        try
        {
            return await salaRepository.ExcluirAsync(request.Id, cancellationToken)
                ? UnitResult.Success<Error>()
                : Error.NotFound("Sala não encontrada.");
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            return Error.Conflict("Sala possui reservas. Desative-a em vez de excluir.");
        }
    }
}
