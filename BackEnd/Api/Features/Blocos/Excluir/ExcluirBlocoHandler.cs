using Api.Common;
using Api.Features.Abstractions;
using CSharpFunctionalExtensions;
using MediatR;
using Npgsql;

namespace Api.Features.Blocos.Excluir;

public sealed class ExcluirBlocoHandler(IBlocoRepository blocoRepository) : IRequestHandler<ExcluirBlocoCommand, UnitResult<Error>>
{
    public async Task<UnitResult<Error>> Handle(ExcluirBlocoCommand request, CancellationToken cancellationToken)
    {
        try
        {
            return await blocoRepository.ExcluirAsync(request.Id, cancellationToken)
                ? UnitResult.Success<Error>()
                : Error.NotFound("Bloco não encontrado.");
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            return Error.Conflict("Bloco possui salas e não pode ser excluído.");
        }
    }
}
