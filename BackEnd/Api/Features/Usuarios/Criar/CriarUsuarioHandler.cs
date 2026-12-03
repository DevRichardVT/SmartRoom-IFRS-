using Api.Common;
using Api.Features.Abstractions;
using Api.Features.Usuarios.Dominio;
using CSharpFunctionalExtensions;
using FluentValidation;
using Npgsql;

namespace Api.Features.Usuarios.Criar;

public sealed class CriarUsuarioHandler(IValidator<CriarUsuarioCommand> validator, IUsuarioRepository usuarios)
{
    public async Task<Result<int, Error>> Handle(CriarUsuarioCommand command, CancellationToken cancellationToken)
    {
        var validacao = await validator.ValidateAsync(command, cancellationToken);
        if (!validacao.IsValid) return validacao.ToError();

        try
        {
            return await usuarios.InserirAsync(new Usuario
            {
                Nome = command.Nome.Trim(), Email = command.Email.Trim().ToLowerInvariant(),
                SenhaHash = BCrypt.Net.BCrypt.HashPassword(command.Senha), Perfil = command.Perfil, Ativo = true
            }, cancellationToken);
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return Error.Conflict("Email já cadastrado.");
        }
    }
}
