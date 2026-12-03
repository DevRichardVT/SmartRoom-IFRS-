using Api.Common;
using Api.Features.Abstractions;
using Api.Features.Usuarios.Modelos;
using CSharpFunctionalExtensions;
using FluentValidation;
using Npgsql;

namespace Api.Features.Usuarios.Atualizar;

public sealed class AtualizarUsuarioHandler(IValidator<AtualizarUsuarioCommand> validator, IUsuarioRepository usuarioRepository)
{
    public async Task<UnitResult<Error>> Handle(AtualizarUsuarioCommand command, CancellationToken cancellationToken)
    {
        var validacao = await validator.ValidateAsync(command, cancellationToken);
        if (!validacao.IsValid) return validacao.ToError();

        var atual = await usuarioRepository.ObterPorIdAsync(command.Id, cancellationToken);
        if (atual is null) return Error.NotFound("Usuário não encontrado.");
        if (atual is { Perfil: Perfil.Admin, Ativo: true } && (command.Perfil != Perfil.Admin || !command.Ativo)
            && await usuarioRepository.ContarAdminsAtivosAsync(cancellationToken) <= 1)
            return Error.Conflict("Não é possível remover o último administrador.");

        try
        {
            var hash = string.IsNullOrEmpty(command.NovaSenha) ? null : BCrypt.Net.BCrypt.HashPassword(command.NovaSenha);
            return await usuarioRepository.AtualizarAsync(command.Id, command.Nome.Trim(), command.Email.Trim().ToLowerInvariant(), command.Perfil, command.Ativo, hash, cancellationToken)
                ? UnitResult.Success<Error>()
                : Error.NotFound("Usuário não encontrado.");
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return Error.Conflict("Email já cadastrado.");
        }
    }
}
