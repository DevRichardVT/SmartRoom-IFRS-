using Api.Common;
using Api.Core.Config;
using Api.Features.Abstractions;
using CSharpFunctionalExtensions;
using FluentValidation;
using MediatR;

namespace Api.Features.Blocos.Auth.Login;

public sealed class LoginHandler(IValidator<LoginCommand> validator, IUsuarioRepository usuarioRepository, ITokenService tokens) : IRequestHandler<LoginCommand, Result<LoginResponse>>
{
    // Hash fictício para gastar o mesmo tempo quando o email não existe (evita enumerar usuários por timing).
    static readonly string HashFicticio = BCrypt.Net.BCrypt.HashPassword("senha-ficticia");

    public async Task<Result<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var validacao = await validator.ValidateAsync(request, cancellationToken);
        if (!validacao.IsValid)
            return Result.Failure<LoginResponse>("Usuario invalido");

        var usuario = await usuarioRepository.ObterPorEmailAsync(request.Email.Trim().ToLowerInvariant(), cancellationToken);

        if (usuario is null)
        {
            BCrypt.Net.BCrypt.Verify(request.Senha, HashFicticio);
            return Result.Failure<LoginResponse>("Email ou senha inválidos.");
        }

        if (!usuario.Ativo || !BCrypt.Net.BCrypt.Verify(request.Senha, usuario.SenhaHash))
            return Result.Failure<LoginResponse>("Email ou senha inválidos.");

        var (token, expiraEm) = tokens.Gerar(usuario);
        return Result.Success(new LoginResponse(token, usuario.Nome, usuario.Perfil, expiraEm));
    }
}