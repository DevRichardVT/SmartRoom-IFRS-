using Api.Common;
using Api.Features.Abstractions;
using Api.Features.Usuarios.Dominio;
using CSharpFunctionalExtensions;
using FluentValidation;
using MediatR;
using Npgsql;

namespace Api.Features.Usuarios.Criar;

public sealed class CriarUsuarioHandler(IValidator<CriarUsuarioCommand> validator, IUsuarioRepository usuarioRepository) : IRequestHandler<CriarUsuarioCommand, Result<int, Error>>
{
    public async Task<Result<int, Error>> Handle(CriarUsuarioCommand request, CancellationToken cancellationToken)
    {
        var validacao = await validator.ValidateAsync(request, cancellationToken);
        if (!validacao.IsValid)
            return validacao.ToError();

        try
        {
            return await usuarioRepository.InserirAsync(new Usuario
            {
                Nome = request.Nome.Trim(),
                Email = request.Email.Trim().ToLowerInvariant(),
                SenhaHash = BCrypt.Net.BCrypt.HashPassword(request.Senha),
                Perfil = request.Perfil,
                Ativo = true
            }, cancellationToken);
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return Error.Conflict("Email já cadastrado.");
        }
    }
}
