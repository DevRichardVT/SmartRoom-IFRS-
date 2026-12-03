using Api.Common;
using Api.Features.Usuarios;
using Api.Infrastructure;
using CSharpFunctionalExtensions;
using FluentValidation;

namespace Api.Features.Auth.Login;

public sealed class LoginHandler(IValidator<LoginCommand> validator, IUsuarioRepository usuarios, ITokenService tokens)
{
    // Hash fictício para gastar o mesmo tempo quando o email não existe (evita enumerar usuários por timing).
    static readonly string HashFicticio = BCrypt.Net.BCrypt.HashPassword("senha-ficticia");

    public async Task<Result<LoginResponse, Error>> Handle(LoginCommand cmd, CancellationToken ct)
    {
        var validacao = await validator.ValidateAsync(cmd, ct);
        if (!validacao.IsValid) return validacao.ToError();

        var usuario = await usuarios.ObterPorEmailAsync(cmd.Email.Trim().ToLowerInvariant(), ct);
        if (usuario is null)
        {
            BCrypt.Net.BCrypt.Verify(cmd.Senha, HashFicticio);
            return Error.Unauthorized("Email ou senha inválidos.");
        }
        if (!usuario.Ativo || !BCrypt.Net.BCrypt.Verify(cmd.Senha, usuario.SenhaHash))
            return Error.Unauthorized("Email ou senha inválidos.");

        var (token, expiraEm) = tokens.Gerar(usuario);
        return new LoginResponse(token, usuario.Nome, usuario.Perfil, expiraEm);
    }
}
