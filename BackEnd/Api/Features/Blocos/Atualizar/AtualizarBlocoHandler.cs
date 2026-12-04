using Api.Common;
using Api.Features.Abstractions;
using CSharpFunctionalExtensions;
using FluentValidation;
using MediatR;
using Npgsql;

namespace Api.Features.Blocos.Atualizar;

public sealed class AtualizarBlocoHandler(IValidator<AtualizarBlocoCommand> validator, IBlocoRepository blocoRepository) : IRequestHandler<AtualizarBlocoCommand, UnitResult<Error>>
{
    public async Task<UnitResult<Error>> Handle(AtualizarBlocoCommand request, CancellationToken cancellationToken)
    {
        var validacao = await validator.ValidateAsync(request, cancellationToken);
        if (!validacao.IsValid)
            return validacao.ToError();

        try
        {
            return await blocoRepository.AtualizarAsync(request.Id, request.Nome.Trim(), cancellationToken)
                ? UnitResult.Success<Error>()
                : Error.NotFound("Bloco não encontrado.");
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return Error.Conflict("Já existe um bloco com esse nome.");
        }
    }
}
