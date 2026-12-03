using Api.Common;
using CSharpFunctionalExtensions;
using FluentValidation;
using Npgsql;

namespace Api.Features.Usuarios.Atualizar;

public sealed class AtualizarUsuarioHandler(IValidator<AtualizarUsuarioCommand> validator, IUsuarioRepository usuarios)
{
    public async Task<UnitResult<Error>> Handle(AtualizarUsuarioCommand cmd, CancellationToken ct)
    {
        var validacao = await validator.ValidateAsync(cmd, ct);
        if (!validacao.IsValid) return validacao.ToError();

        var atual = await usuarios.ObterPorIdAsync(cmd.Id, ct);
        if (atual is null) return Error.NotFound("Usuário não encontrado.");
        if (atual is { Perfil: Perfil.Admin, Ativo: true } && (cmd.Perfil != Perfil.Admin || !cmd.Ativo)
            && await usuarios.ContarAdminsAtivosAsync(ct) <= 1)
            return Error.Conflict("Não é possível remover o último administrador.");

        try
        {
            var hash = string.IsNullOrEmpty(cmd.NovaSenha) ? null : BCrypt.Net.BCrypt.HashPassword(cmd.NovaSenha);
            return await usuarios.AtualizarAsync(cmd.Id, cmd.Nome.Trim(), cmd.Email.Trim().ToLowerInvariant(), cmd.Perfil, cmd.Ativo, hash, ct)
                ? UnitResult.Success<Error>()
                : Error.NotFound("Usuário não encontrado.");
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return Error.Conflict("Email já cadastrado.");
        }
    }
}
