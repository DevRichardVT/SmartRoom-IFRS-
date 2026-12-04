using Api.Common;
using Api.Features.Abstractions;
using CSharpFunctionalExtensions;
using FluentValidation;
using MediatR;
using Npgsql;

namespace Api.Features.Salas.Criar;

public sealed class CriarSalaHandler(IValidator<CriarSalaCommand> validator, ISalaRepository salaRepository) : IRequestHandler<CriarSalaCommand, Result<int, Error>>
{
    public async Task<Result<int, Error>> Handle(CriarSalaCommand request, CancellationToken cancellationToken)
    {
        var validacao = await validator.ValidateAsync(request, cancellationToken);
        if (!validacao.IsValid)
            return validacao.ToError();

        try
        {
            return await salaRepository.InserirAsync(request.BlocoId, request.Nome.Trim(), request.Tipo, request.Capacidade, cancellationToken);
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
