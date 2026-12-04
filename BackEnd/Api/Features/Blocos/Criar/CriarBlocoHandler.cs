using Api.Common;
using Api.Features.Abstractions;
using CSharpFunctionalExtensions;
using FluentValidation;
using MediatR;
using Npgsql;

namespace Api.Features.Blocos.Criar;

public sealed class CriarBlocoHandler(IValidator<CriarBlocoCommand> validator, IBlocoRepository blocoRepository) : IRequestHandler<CriarBlocoCommand, Result<int, Error>>
{
    public async Task<Result<int, Error>> Handle(CriarBlocoCommand request, CancellationToken cancellationToken)
    {
        var validacao = await validator.ValidateAsync(request, cancellationToken);
        if (!validacao.IsValid)
            return validacao.ToError();

        try
        {
            return await blocoRepository.InserirAsync(request.Nome.Trim(), cancellationToken);
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return Error.Conflict("Já existe um bloco com esse nome.");
        }
    }
}
