using Api.Common;
using Api.Features.Abstractions;
using Api.Infrastructure.Repositories;
using CSharpFunctionalExtensions;
using FluentValidation;
using Npgsql;

namespace Api.Features.Blocos.Criar;

public sealed class CriarBlocoHandler(IValidator<CriarBlocoCommand> validator, IBlocoRepository blocos)
{
    public async Task<Result<int, Error>> Handle(CriarBlocoCommand command, CancellationToken cancellationToken)
    {
        var validacao = await validator.ValidateAsync(command, cancellationToken);
        if (!validacao.IsValid) return validacao.ToError();

        try { return await blocos.InserirAsync(command.Nome.Trim(), cancellationToken); }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return Error.Conflict("Já existe um bloco com esse nome.");
        }
    }
}
