using Api.Features.Abstractions;
using Api.Features.Salas.Models;
using Api.Features.Salas.Response;
using Dapper;
using Npgsql;

namespace Api.Infrastructure.Repositories;

public sealed class SalaRepository(NpgsqlDataSource database) : ISalaRepository
{
    public async Task<SalaResponse?> ObterPorIdAsync(int id, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);

        const string sql = @"
            SELECT s.id,
                   s.bloco_id,
                   b.nome AS bloco,
                   s.nome,
                   s.tipo,
                   s.capacidade,
                   s.ativa
              FROM salas s JOIN blocos b ON b.id = s.bloco_id
             WHERE s.id = @id";

        var command = new CommandDefinition(sql, new { id }, cancellationToken: cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<SalaResponse>(command);
    }

    public async Task<int> InserirAsync(int blocoId, string nome, TipoSala tipo, int capacidade, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);

        const string sql = @"
            INSERT INTO salas (bloco_id, nome, tipo, capacidade)
            VALUES (@blocoId, @nome, @tipo, @capacidade)
            RETURNING id";

        var command = new CommandDefinition(sql, new { blocoId, nome, tipo = tipo.ToString(), capacidade }, cancellationToken: cancellationToken);

        return await connection.ExecuteScalarAsync<int>(command);
    }

    public async Task<bool> AtualizarAsync(int id, int blocoId, string nome, TipoSala tipo, int capacidade, bool ativa, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);

        const string sql = @"
            UPDATE salas
               SET bloco_id   = @blocoId,
                   nome       = @nome,
                   tipo       = @tipo,
                   capacidade = @capacidade,
                   ativa      = @ativa
             WHERE id = @id";

        var command = new CommandDefinition(sql, new { id, blocoId, nome, tipo = tipo.ToString(), capacidade, ativa }, cancellationToken: cancellationToken);

        return await connection.ExecuteAsync(command) > 0;
    }

    public async Task<bool> ExcluirAsync(int id, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);

        const string sql = @"
            DELETE FROM salas
             WHERE id = @id";

        var command = new CommandDefinition(sql, new { id }, cancellationToken: cancellationToken);

        return await connection.ExecuteAsync(command) > 0;
    }
}
