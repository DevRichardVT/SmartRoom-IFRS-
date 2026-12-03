using Api.Features.Blocos.Response;

namespace Api.Features.Blocos.Queries;

public interface IBlocosQueries 
{
    Task<IEnumerable<BlocoResponse>> ListarAsync(CancellationToken cancellationToken);
}