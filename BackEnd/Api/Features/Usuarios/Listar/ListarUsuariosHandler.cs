using Api.Common;
using Api.Features.Abstractions;
using Api.Features.Usuarios.Response;
using CSharpFunctionalExtensions;

namespace Api.Features.Usuarios.Listar;

public sealed class ListarUsuariosHandler(IUsuarioRepository usuarios)
{
    public async Task<Result<IReadOnlyList<UsuarioResponse>, Error>> Handle(CancellationToken cancellationToken) =>
        Result.Success<IReadOnlyList<UsuarioResponse>, Error>(await usuarios.ListarAsync(cancellationToken));
}
