using Api.Common;
using CSharpFunctionalExtensions;
using FluentValidation;
using Npgsql;

namespace Api.Features.Usuarios.Criar;

public sealed class CriarUsuarioHandler(IValidator<CriarUsuarioCommand> validator, IUsuarioRepository usuarios)
{
    public async Task<Result<int, Error>> Handle(CriarUsuarioCommand cmd, CancellationToken ct)
    {
        var validacao = await validator.ValidateAsync(cmd, ct);
        if (!validacao.IsValid) return validacao.ToError();

        try
        {
            return await usuarios.InserirAsync(new Usuario
            {
                Nome = cmd.Nome.Trim(), Email = cmd.Email.Trim().ToLowerInvariant(),
                SenhaHash = BCrypt.Net.BCrypt.HashPassword(cmd.Senha), Perfil = cmd.Perfil, Ativo = true
            }, ct);
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return Error.Conflict("Email já cadastrado.");
        }
    }
}
