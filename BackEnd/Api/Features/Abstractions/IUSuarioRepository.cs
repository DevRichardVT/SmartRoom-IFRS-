using Api.Features.Usuarios.Dominio;
using Api.Features.Usuarios.Modelos;
using Api.Features.Usuarios.Response;

namespace Api.Features.Abstractions;

public interface IUsuarioRepository
{
    Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken cancellationToken);
    Task<Usuario?> ObterPorIdAsync(int id, CancellationToken cancellationToken);
    Task<bool> ExisteAdminAsync(CancellationToken cancellationToken);
    Task<int> InserirAsync(Usuario u, CancellationToken cancellationToken);
    Task<IReadOnlyList<UsuarioResponse>> ListarAsync(CancellationToken cancellationToken);
    Task<bool> AtualizarAsync(int id, string nome, string email, Perfil perfil, bool ativo, string? senhaHash, CancellationToken cancellationToken);
    Task<bool> ExcluirAsync(int id, CancellationToken cancellationToken);
    Task<int> ContarAdminsAtivosAsync(CancellationToken cancellationToken);
}