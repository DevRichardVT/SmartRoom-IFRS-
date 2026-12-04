using Api.Features.Usuarios.Dominio;
using Api.Features.Usuarios.Modelos;

namespace Api.Features.Abstractions;

public interface IUsuarioRepository
{
    Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken cancellationToken);
    Task<Usuario?> ObterPorIdAsync(int id, CancellationToken cancellationToken);
    Task<bool> ExisteAdminAsync(CancellationToken cancellationToken);
    Task<int> InserirAsync(Usuario usuario, CancellationToken cancellationToken);
    Task<bool> AtualizarAsync(int id, string nome, string email, Perfil perfil, bool ativo, string? senhaHash, CancellationToken cancellationToken);
    Task<bool> ExcluirAsync(int id, CancellationToken cancellationToken);
    Task<int> ContarAdminsAtivosAsync(CancellationToken cancellationToken);
}
