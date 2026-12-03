using Api.Common;
using CSharpFunctionalExtensions;

namespace Api.Features.Blocos.Listar;

public sealed class ListarBlocosHandler(IBlocoRepository blocos)
{
    public async Task<Result<IReadOnlyList<BlocoResponse>, Error>> Handle(CancellationToken ct) =>
        Result.Success<IReadOnlyList<BlocoResponse>, Error>(await blocos.ListarAsync(ct));
}
