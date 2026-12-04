namespace Api.Features.Abstractions;

public interface IBlocoRepository
{
    Task<int> InserirAsync(string nome, CancellationToken cancellationToken);
    Task<bool> AtualizarAsync(int id, string nome, CancellationToken cancellationToken);
    Task<bool> ExcluirAsync(int id, CancellationToken cancellationToken);
}
