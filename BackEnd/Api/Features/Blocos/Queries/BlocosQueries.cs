using Api.Features.Blocos.Response;
using Dapper;
using Npgsql;

namespace Api.Features.Blocos.Queries;

public class BlocosQueries(NpgsqlDataSource database) : IBlocosQueries
{
    public async Task<IEnumerable<BlocoResponse>> ListarAsync(CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);

        const string sql = @"
            SELECT b.id,
                   b.nome,
                   count(s.id)::int AS quantidade_salas
              FROM blocos b LEFT JOIN salas s ON s.bloco_id = b.id
             GROUP BY b.id, b.nome ORDER BY b.nome";

        var command = new CommandDefinition(sql, cancellationToken: cancellationToken);

        return await connection.QueryAsync<BlocoResponse>(command);
    }
}