using Api.Common;
using Api.Features.Abstractions;
using Api.Features.Usuarios.Modelos;
using CSharpFunctionalExtensions;
using FluentValidation;
using MediatR;
using Npgsql;

namespace Api.Features.Usuarios.Atualizar;

public sealed class AtualizarUsuarioHandler(IValidator<AtualizarUsuarioCommand> validator, IUsuarioRepository usuarioRepository) : IRequestHandler<AtualizarUsuarioCommand, UnitResult<Error>>
{
    public async Task<UnitResult<Error>> Handle(AtualizarUsuarioCommand request, CancellationToken cancellationToken)
    {
        var validacao = await validator.ValidateAsync(request, cancellationToken);
        if (!validacao.IsValid)
            return validacao.ToError();

        var atual = await usuarioRepository.ObterPorIdAsync(request.Id, cancellationToken);
        if (atual is null)
            return Error.NotFound("Usuário não encontrado.");
        if (atual is { Perfil: Perfil.Admin, Ativo: true } && (request.Perfil != Perfil.Admin || !request.Ativo)
            && await usuarioRepository.ContarAdminsAtivosAsync(cancellationToken) <= 1)
            return Error.Conflict("Não é possível remover o último administrador.");

        try
        {
            var hash = string.IsNullOrEmpty(request.NovaSenha) ? null : BCrypt.Net.BCrypt.HashPassword(request.NovaSenha);
            return await usuarioRepository.AtualizarAsync(request.Id, request.Nome.Trim(), request.Email.Trim().ToLowerInvariant(), request.Perfil, request.Ativo, hash, cancellationToken)
                ? UnitResult.Success<Error>()
                : Error.NotFound("Usuário não encontrado.");
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return Error.Conflict("Email já cadastrado.");
        }
    }
}
