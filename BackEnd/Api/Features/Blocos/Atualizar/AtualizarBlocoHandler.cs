using Api.Common;
using CSharpFunctionalExtensions;
using FluentValidation;
using Npgsql;

namespace Api.Features.Blocos.Atualizar;

public sealed class AtualizarBlocoHandler(IValidator<AtualizarBlocoCommand> validator, IBlocoRepository blocos)
{
    public async Task<UnitResult<Error>> Handle(AtualizarBlocoCommand cmd, CancellationToken ct)
    {
        var validacao = await validator.ValidateAsync(cmd, ct);
        if (!validacao.IsValid) return validacao.ToError();

        try
        {
            return await blocos.AtualizarAsync(cmd.Id, cmd.Nome.Trim(), ct)
                ? UnitResult.Success<Error>()
                : Error.NotFound("Bloco não encontrado.");
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return Error.Conflict("Já existe um bloco com esse nome.");
        }
    }
}
