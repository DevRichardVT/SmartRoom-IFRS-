using Dapper;
using Npgsql;

namespace Api.Features.Blocos;

public interface IBlocoRepository
{
    Task<IReadOnlyList<BlocoResponse>> ListarAsync(CancellationToken ct);
    Task<int> InserirAsync(string nome, CancellationToken ct);
    Task<bool> AtualizarAsync(int id, string nome, CancellationToken ct);
    Task<bool> ExcluirAsync(int id, CancellationToken ct);
}

public sealed class BlocoRepository(NpgsqlDataSource db) : IBlocoRepository
{
    public async Task<IReadOnlyList<BlocoResponse>> ListarAsync(CancellationToken ct)
    {
        await using var con = await db.OpenConnectionAsync(ct);
        return (await con.QueryAsync<BlocoResponse>(new CommandDefinition(
            """
            SELECT b.id, b.nome, count(s.id)::int AS quantidade_salas
            FROM blocos b LEFT JOIN salas s ON s.bloco_id = b.id
            GROUP BY b.id, b.nome ORDER BY b.nome
            """, cancellationToken: ct))).AsList();
    }

    public async Task<int> InserirAsync(string nome, CancellationToken ct)
    {
        await using var con = await db.OpenConnectionAsync(ct);
        return await con.ExecuteScalarAsync<int>(new CommandDefinition(
            "INSERT INTO blocos (nome) VALUES (@nome) RETURNING id", new { nome }, cancellationToken: ct));
    }

    public async Task<bool> AtualizarAsync(int id, string nome, CancellationToken ct)
    {
        await using var con = await db.OpenConnectionAsync(ct);
        return await con.ExecuteAsync(new CommandDefinition(
            "UPDATE blocos SET nome = @nome WHERE id = @id", new { id, nome }, cancellationToken: ct)) > 0;
    }

    public async Task<bool> ExcluirAsync(int id, CancellationToken ct)
    {
        await using var con = await db.OpenConnectionAsync(ct);
        return await con.ExecuteAsync(new CommandDefinition(
            "DELETE FROM blocos WHERE id = @id", new { id }, cancellationToken: ct)) > 0;
    }
}
