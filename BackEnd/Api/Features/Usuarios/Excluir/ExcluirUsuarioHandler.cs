using Api.Common;
using Api.Features.Abstractions;
using Api.Features.Usuarios.Modelos;
using CSharpFunctionalExtensions;
using Npgsql;

namespace Api.Features.Usuarios.Excluir;

public sealed class ExcluirUsuarioHandler(IUsuarioRepository usuarios, ICurrentUser usuario)
{
    public async Task<UnitResult<Error>> Handle(int id, CancellationToken cancellationToken)
    {
        if (id == usuario.Id) return Error.Validation("Você não pode excluir o próprio usuário.");

        var atual = await usuarios.ObterPorIdAsync(id, cancellationToken);
        if (atual is null) return Error.NotFound("Usuário não encontrado.");
        if (atual is { Perfil: Perfil.Admin, Ativo: true } && await usuarios.ContarAdminsAtivosAsync(cancellationToken) <= 1)
            return Error.Conflict("Não é possível remover o último administrador.");

        try
        {
            return await usuarios.ExcluirAsync(id, cancellationToken)
                ? UnitResult.Success<Error>()
                : Error.NotFound("Usuário não encontrado.");
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            return Error.Conflict("Usuário possui reservas. Desative-o em vez de excluir.");
        }
    }
}
