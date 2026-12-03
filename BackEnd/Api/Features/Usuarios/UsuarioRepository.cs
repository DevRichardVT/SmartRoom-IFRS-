using Dapper;
using Npgsql;

namespace Api.Features.Usuarios;

public interface IUsuarioRepository
{
    Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken ct);
    Task<Usuario?> ObterPorIdAsync(int id, CancellationToken ct);
    Task<bool> ExisteAdminAsync(CancellationToken ct);
    Task<int> InserirAsync(Usuario u, CancellationToken ct);
    Task<IReadOnlyList<UsuarioResponse>> ListarAsync(CancellationToken ct);
    Task<bool> AtualizarAsync(int id, string nome, string email, Perfil perfil, bool ativo, string? senhaHash, CancellationToken ct);
    Task<bool> ExcluirAsync(int id, CancellationToken ct);
    Task<int> ContarAdminsAtivosAsync(CancellationToken ct);
}

public sealed class UsuarioRepository(NpgsqlDataSource db) : IUsuarioRepository
{
    const string Colunas = "id, nome, email, senha_hash, perfil, ativo, criado_em";

    public async Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken ct)
    {
        await using var con = await db.OpenConnectionAsync(ct);
        return await con.QuerySingleOrDefaultAsync<Usuario>(new CommandDefinition(
            $"SELECT {Colunas} FROM usuarios WHERE lower(email) = @email", new { email }, cancellationToken: ct));
    }

    public async Task<Usuario?> ObterPorIdAsync(int id, CancellationToken ct)
    {
        await using var con = await db.OpenConnectionAsync(ct);
        return await con.QuerySingleOrDefaultAsync<Usuario>(new CommandDefinition(
            $"SELECT {Colunas} FROM usuarios WHERE id = @id", new { id }, cancellationToken: ct));
    }

    public async Task<bool> ExisteAdminAsync(CancellationToken ct)
    {
        await using var con = await db.OpenConnectionAsync(ct);
        return await con.ExecuteScalarAsync<bool>(new CommandDefinition(
            "SELECT EXISTS (SELECT 1 FROM usuarios WHERE perfil = 'Admin')", cancellationToken: ct));
    }

    public async Task<int> InserirAsync(Usuario u, CancellationToken ct)
    {
        await using var con = await db.OpenConnectionAsync(ct);
        return await con.ExecuteScalarAsync<int>(new CommandDefinition(
            """
            INSERT INTO usuarios (nome, email, senha_hash, perfil, ativo)
            VALUES (@Nome, @Email, @SenhaHash, @perfil, @Ativo) RETURNING id
            """,
            new { u.Nome, u.Email, u.SenhaHash, perfil = u.Perfil.ToString(), u.Ativo }, cancellationToken: ct));
    }

    public async Task<IReadOnlyList<UsuarioResponse>> ListarAsync(CancellationToken ct)
    {
        await using var con = await db.OpenConnectionAsync(ct);
        return (await con.QueryAsync<UsuarioResponse>(new CommandDefinition(
            "SELECT id, nome, email, perfil, ativo FROM usuarios ORDER BY nome", cancellationToken: ct))).AsList();
    }

    public async Task<bool> AtualizarAsync(int id, string nome, string email, Perfil perfil, bool ativo, string? senhaHash, CancellationToken ct)
    {
        await using var con = await db.OpenConnectionAsync(ct);
        return await con.ExecuteAsync(new CommandDefinition(
            """
            UPDATE usuarios SET nome = @nome, email = @email, perfil = @perfil, ativo = @ativo,
                   senha_hash = COALESCE(@senhaHash, senha_hash)
            WHERE id = @id
            """,
            new { id, nome, email, perfil = perfil.ToString(), ativo, senhaHash }, cancellationToken: ct)) > 0;
    }

    public async Task<bool> ExcluirAsync(int id, CancellationToken ct)
    {
        await using var con = await db.OpenConnectionAsync(ct);
        return await con.ExecuteAsync(new CommandDefinition(
            "DELETE FROM usuarios WHERE id = @id", new { id }, cancellationToken: ct)) > 0;
    }

    public async Task<int> ContarAdminsAtivosAsync(CancellationToken ct)
    {
        await using var con = await db.OpenConnectionAsync(ct);
        return await con.ExecuteScalarAsync<int>(new CommandDefinition(
            "SELECT count(*) FROM usuarios WHERE perfil = 'Admin' AND ativo", cancellationToken: ct));
    }
}
