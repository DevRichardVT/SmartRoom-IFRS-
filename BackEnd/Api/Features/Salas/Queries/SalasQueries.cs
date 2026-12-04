using Api.Features.Salas.Models;
using Api.Features.Salas.Response;
using Dapper;
using Npgsql;

namespace Api.Features.Salas.Queries;

public class SalasQueries(NpgsqlDataSource database) : ISalasQueries
{
    public async Task<IEnumerable<SalaResponse>> ListarAsync(int? blocoId, TipoSala? tipo, CancellationToken cancellationToken)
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
             WHERE (@blocoId::int IS NULL OR s.bloco_id = @blocoId)
               AND (@tipo::varchar IS NULL OR s.tipo = @tipo)
             ORDER BY b.nome, s.nome";

        var command = new CommandDefinition(sql, new { blocoId, tipo = tipo?.ToString() }, cancellationToken: cancellationToken);

        return await connection.QueryAsync<SalaResponse>(command);
    }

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
}
