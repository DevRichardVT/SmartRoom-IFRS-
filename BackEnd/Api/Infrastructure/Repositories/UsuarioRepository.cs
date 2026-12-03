using Api.Features.Abstractions;
using Api.Features.Usuarios.Dominio;
using Api.Features.Usuarios.Modelos;
using Api.Features.Usuarios.Response;
using Dapper;
using Npgsql;

namespace Api.Infrastructure.Repositories;

public sealed class UsuarioRepository(NpgsqlDataSource database) : IUsuarioRepository
{
    const string Colunas = "id, nome, email, senha_hash, perfil, ativo, criado_em";

    public async Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<Usuario>(new CommandDefinition(
            $"SELECT {Colunas} FROM usuarios WHERE lower(email) = @email", new { email }, cancellationToken: cancellationToken));
    }

    public async Task<Usuario?> ObterPorIdAsync(int id, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<Usuario>(new CommandDefinition(
            $"SELECT {Colunas} FROM usuarios WHERE id = @id", new { id }, cancellationToken: cancellationToken));
    }

    public async Task<bool> ExisteAdminAsync(CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);
        return await connection.ExecuteScalarAsync<bool>(new CommandDefinition(
            "SELECT EXISTS (SELECT 1 FROM usuarios WHERE perfil = 'Admin')", cancellationToken: cancellationToken));
    }

    public async Task<int> InserirAsync(Usuario usuario, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);
        return await connection.ExecuteScalarAsync<int>(new CommandDefinition(
            """
            INSERT INTO usuarios (nome, email, senha_hash, perfil, ativo)
            VALUES (@Nome, @Email, @SenhaHash, @perfil, @Ativo) RETURNING id
            """,
            new { usuario.Nome, usuario.Email, usuario.SenhaHash, perfil = usuario.Perfil.ToString(), usuario.Ativo }, cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<UsuarioResponse>> ListarAsync(CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);
        return (await connection.QueryAsync<UsuarioResponse>(new CommandDefinition(
            "SELECT id, nome, email, perfil, ativo FROM usuarios ORDER BY nome", cancellationToken: cancellationToken))).AsList();
    }

    public async Task<bool> AtualizarAsync(int id, string nome, string email, Perfil perfil, bool ativo, string? senhaHash, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);
        return await connection.ExecuteAsync(new CommandDefinition(
            """
            UPDATE usuarios SET nome = @nome, email = @email, perfil = @perfil, ativo = @ativo,
                   senha_hash = COALESCE(@senhaHash, senha_hash)
            WHERE id = @id
            """,
            new { id, nome, email, perfil = perfil.ToString(), ativo, senhaHash }, cancellationToken: cancellationToken)) > 0;
    }

    public async Task<bool> ExcluirAsync(int id, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);
        return await connection.ExecuteAsync(new CommandDefinition(
            "DELETE FROM usuarios WHERE id = @id", new { id }, cancellationToken: cancellationToken)) > 0;
    }

    public async Task<int> ContarAdminsAtivosAsync(CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);
        return await connection.ExecuteScalarAsync<int>(new CommandDefinition(
            "SELECT count(*) FROM usuarios WHERE perfil = 'Admin' AND ativo", cancellationToken: cancellationToken));
    }
}