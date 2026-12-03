using Api.Features.Abstractions;
using Api.Features.Salas.Models;
using Api.Features.Salas.Response;
using Dapper;
using Npgsql;

namespace Api.Infrastructure.Repositories;

public sealed class SalaRepository(NpgsqlDataSource database) : ISalaRepository
{
    const string Select =
        "SELECT s.id, s.bloco_id, b.nome AS bloco, s.nome, s.tipo, s.capacidade, s.ativa FROM salas s JOIN blocos b ON b.id = s.bloco_id";

    public async Task<IReadOnlyList<SalaResponse>> ListarAsync(int? blocoId, TipoSala? tipo, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);
        return (await connection.QueryAsync<SalaResponse>(new CommandDefinition(
            Select + " WHERE (@blocoId::int IS NULL OR s.bloco_id = @blocoId) AND (@tipo::varchar IS NULL OR s.tipo = @tipo) ORDER BY b.nome, s.nome",
            new { blocoId, tipo = tipo?.ToString() }, cancellationToken: cancellationToken))).AsList();
    }

    public async Task<SalaResponse?> ObterPorIdAsync(int id, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<SalaResponse>(new CommandDefinition(
            Select + " WHERE s.id = @id", new { id }, cancellationToken: cancellationToken));
    }

    public async Task<int> InserirAsync(int blocoId, string nome, TipoSala tipo, int capacidade, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);
        return await connection.ExecuteScalarAsync<int>(new CommandDefinition(
            "INSERT INTO salas (bloco_id, nome, tipo, capacidade) VALUES (@blocoId, @nome, @tipo, @capacidade) RETURNING id",
            new { blocoId, nome, tipo = tipo.ToString(), capacidade }, cancellationToken: cancellationToken));
    }

    public async Task<bool> AtualizarAsync(int id, int blocoId, string nome, TipoSala tipo, int capacidade, bool ativa, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);
        return await connection.ExecuteAsync(new CommandDefinition(
            "UPDATE salas SET bloco_id = @blocoId, nome = @nome, tipo = @tipo, capacidade = @capacidade, ativa = @ativa WHERE id = @id",
            new { id, blocoId, nome, tipo = tipo.ToString(), capacidade, ativa }, cancellationToken: cancellationToken)) > 0;
    }

    public async Task<bool> ExcluirAsync(int id, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);
        return await connection.ExecuteAsync(new CommandDefinition(
            "DELETE FROM salas WHERE id = @id", new { id }, cancellationToken: cancellationToken)) > 0;
    }
}
