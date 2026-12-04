using Api.Features.Abstractions;
using Api.Features.Usuarios.Dominio;
using Api.Features.Usuarios.Modelos;
using Dapper;
using Npgsql;

namespace Api.Infrastructure.Repositories;

public sealed class UsuarioRepository(NpgsqlDataSource database) : IUsuarioRepository
{
    public async Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);

        const string sql = @"
            SELECT id,
                   nome,
                   email,
                   senha_hash,
                   perfil,
                   ativo,
                   criado_em
              FROM usuarios
             WHERE lower(email) = @email";

        var command = new CommandDefinition(sql, new { email }, cancellationToken: cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<Usuario>(command);
    }

    public async Task<Usuario?> ObterPorIdAsync(int id, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);

        const string sql = @"
            SELECT id,
                   nome,
                   email,
                   senha_hash,
                   perfil,
                   ativo,
                   criado_em
              FROM usuarios
             WHERE id = @id";

        var command = new CommandDefinition(sql, new { id }, cancellationToken: cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<Usuario>(command);
    }

    public async Task<bool> ExisteAdminAsync(CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);

        const string sql = @"
            SELECT EXISTS (SELECT 1 FROM usuarios WHERE perfil = 'Admin')";

        var command = new CommandDefinition(sql, cancellationToken: cancellationToken);

        return await connection.ExecuteScalarAsync<bool>(command);
    }

    public async Task<int> InserirAsync(Usuario usuario, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);

        const string sql = @"
            INSERT INTO usuarios (nome, email, senha_hash, perfil, ativo)
            VALUES (@Nome, @Email, @SenhaHash, @perfil, @Ativo)
            RETURNING id";

        var command = new CommandDefinition(sql, new { usuario.Nome, usuario.Email, usuario.SenhaHash, perfil = usuario.Perfil.ToString(), usuario.Ativo }, cancellationToken: cancellationToken);

        return await connection.ExecuteScalarAsync<int>(command);
    }

    public async Task<bool> AtualizarAsync(int id, string nome, string email, Perfil perfil, bool ativo, string? senhaHash, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);

        const string sql = @"
            UPDATE usuarios
               SET nome       = @nome,
                   email      = @email,
                   perfil     = @perfil,
                   ativo      = @ativo,
                   senha_hash = COALESCE(@senhaHash, senha_hash)
             WHERE id = @id";

        var command = new CommandDefinition(sql, new { id, nome, email, perfil = perfil.ToString(), ativo, senhaHash }, cancellationToken: cancellationToken);

        return await connection.ExecuteAsync(command) > 0;
    }

    public async Task<bool> ExcluirAsync(int id, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);

        const string sql = @"
            DELETE FROM usuarios
             WHERE id = @id";

        var command = new CommandDefinition(sql, new { id }, cancellationToken: cancellationToken);

        return await connection.ExecuteAsync(command) > 0;
    }

    public async Task<int> ContarAdminsAtivosAsync(CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);

        const string sql = @"
            SELECT count(*)
              FROM usuarios
             WHERE perfil = 'Admin' AND ativo";

        var command = new CommandDefinition(sql, cancellationToken: cancellationToken);

        return await connection.ExecuteScalarAsync<int>(command);
    }
}
