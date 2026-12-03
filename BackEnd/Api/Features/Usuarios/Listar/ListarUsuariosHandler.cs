using Api.Common;
using CSharpFunctionalExtensions;

namespace Api.Features.Usuarios.Listar;

public sealed class ListarUsuariosHandler(IUsuarioRepository usuarios)
{
    public async Task<Result<IReadOnlyList<UsuarioResponse>, Error>> Handle(CancellationToken ct) =>
        Result.Success<IReadOnlyList<UsuarioResponse>, Error>(await usuarios.ListarAsync(ct));
}
