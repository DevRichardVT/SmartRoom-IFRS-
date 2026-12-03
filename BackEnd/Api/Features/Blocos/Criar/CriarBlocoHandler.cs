using Api.Common;
using CSharpFunctionalExtensions;
using FluentValidation;
using Npgsql;

namespace Api.Features.Blocos.Criar;

public sealed class CriarBlocoHandler(IValidator<CriarBlocoCommand> validator, IBlocoRepository blocos)
{
    public async Task<Result<int, Error>> Handle(CriarBlocoCommand cmd, CancellationToken ct)
    {
        var validacao = await validator.ValidateAsync(cmd, ct);
        if (!validacao.IsValid) return validacao.ToError();

        try { return await blocos.InserirAsync(cmd.Nome.Trim(), ct); }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return Error.Conflict("Já existe um bloco com esse nome.");
        }
    }
}
