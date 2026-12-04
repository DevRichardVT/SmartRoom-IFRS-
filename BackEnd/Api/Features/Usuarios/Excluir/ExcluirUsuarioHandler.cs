using Api.Common;
using Api.Features.Abstractions;
using Api.Features.Usuarios.Modelos;
using CSharpFunctionalExtensions;
using MediatR;
using Npgsql;

namespace Api.Features.Usuarios.Excluir;

public sealed class ExcluirUsuarioHandler(IUsuarioRepository usuarioRepository, ICurrentUser usuario) : IRequestHandler<ExcluirUsuarioCommand, UnitResult<Error>>
{
    public async Task<UnitResult<Error>> Handle(ExcluirUsuarioCommand request, CancellationToken cancellationToken)
    {
        if (request.Id == usuario.Id)
            return Error.Validation("Você não pode excluir o próprio usuário.");

        var atual = await usuarioRepository.ObterPorIdAsync(request.Id, cancellationToken);
        if (atual is null)
            return Error.NotFound("Usuário não encontrado.");
        if (atual is { Perfil: Perfil.Admin, Ativo: true } && await usuarioRepository.ContarAdminsAtivosAsync(cancellationToken) <= 1)
            return Error.Conflict("Não é possível remover o último administrador.");

        try
        {
            return await usuarioRepository.ExcluirAsync(request.Id, cancellationToken)
                ? UnitResult.Success<Error>()
                : Error.NotFound("Usuário não encontrado.");
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            return Error.Conflict("Usuário possui reservas. Desative-o em vez de excluir.");
        }
    }
}
