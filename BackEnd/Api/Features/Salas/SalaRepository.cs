using Dapper;
using Npgsql;

namespace Api.Features.Salas;

public interface ISalaRepository
{
    Task<IReadOnlyList<SalaResponse>> ListarAsync(int? blocoId, TipoSala? tipo, CancellationToken ct);
    Task<SalaResponse?> ObterPorIdAsync(int id, CancellationToken ct);
    Task<int> InserirAsync(int blocoId, string nome, TipoSala tipo, int capacidade, CancellationToken ct);
    Task<bool> AtualizarAsync(int id, int blocoId, string nome, TipoSala tipo, int capacidade, bool ativa, CancellationToken ct);
    Task<bool> ExcluirAsync(int id, CancellationToken ct);
}

public sealed class SalaRepository(NpgsqlDataSource db) : ISalaRepository
{
    const string Select =
        "SELECT s.id, s.bloco_id, b.nome AS bloco, s.nome, s.tipo, s.capacidade, s.ativa FROM salas s JOIN blocos b ON b.id = s.bloco_id";

    public async Task<IReadOnlyList<SalaResponse>> ListarAsync(int? blocoId, TipoSala? tipo, CancellationToken ct)
    {
        await using var con = await db.OpenConnectionAsync(ct);
        return (await con.QueryAsync<SalaResponse>(new CommandDefinition(
            Select + " WHERE (@blocoId::int IS NULL OR s.bloco_id = @blocoId) AND (@tipo::varchar IS NULL OR s.tipo = @tipo) ORDER BY b.nome, s.nome",
            new { blocoId, tipo = tipo?.ToString() }, cancellationToken: ct))).AsList();
    }

    public async Task<SalaResponse?> ObterPorIdAsync(int id, CancellationToken ct)
    {
        await using var con = await db.OpenConnectionAsync(ct);
        return await con.QuerySingleOrDefaultAsync<SalaResponse>(new CommandDefinition(
            Select + " WHERE s.id = @id", new { id }, cancellationToken: ct));
    }

    public async Task<int> InserirAsync(int blocoId, string nome, TipoSala tipo, int capacidade, CancellationToken ct)
    {
        await using var con = await db.OpenConnectionAsync(ct);
        return await con.ExecuteScalarAsync<int>(new CommandDefinition(
            "INSERT INTO salas (bloco_id, nome, tipo, capacidade) VALUES (@blocoId, @nome, @tipo, @capacidade) RETURNING id",
            new { blocoId, nome, tipo = tipo.ToString(), capacidade }, cancellationToken: ct));
    }

    public async Task<bool> AtualizarAsync(int id, int blocoId, string nome, TipoSala tipo, int capacidade, bool ativa, CancellationToken ct)
    {
        await using var con = await db.OpenConnectionAsync(ct);
        return await con.ExecuteAsync(new CommandDefinition(
            "UPDATE salas SET bloco_id = @blocoId, nome = @nome, tipo = @tipo, capacidade = @capacidade, ativa = @ativa WHERE id = @id",
            new { id, blocoId, nome, tipo = tipo.ToString(), capacidade, ativa }, cancellationToken: ct)) > 0;
    }

    public async Task<bool> ExcluirAsync(int id, CancellationToken ct)
    {
        await using var con = await db.OpenConnectionAsync(ct);
        return await con.ExecuteAsync(new CommandDefinition(
            "DELETE FROM salas WHERE id = @id", new { id }, cancellationToken: ct)) > 0;
    }
}
