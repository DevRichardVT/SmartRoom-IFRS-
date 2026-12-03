using Api.Features.Abstractions;
using Api.Features.Blocos.Response;
using Dapper;
using Npgsql;

namespace Api.Infrastructure.Repositories;

public sealed class BlocoRepository(NpgsqlDataSource database) : IBlocoRepository
{
    public async Task<IEnumerable<BlocoResponse>> ListarAsync(CancellationToken cancellationToken)
    {
        var connection = await database.OpenConnectionAsync(cancellationToken);

        const string sql = @"
            SELECT b.id,
                   b.nome,
                   count(s.id)::int AS quantidade_salas
              FROM blocos b LEFT JOIN salas s ON s.bloco_id = b.id
             GROUP BY b.id, b.nome ORDER BY b.nome";

        var command = new CommandDefinition(sql, cancellationToken: cancellationToken);

        return await connection.QueryAsync<BlocoResponse>(command);
    }

    public async Task<int> InserirAsync(string nome, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);
        return await connection.ExecuteScalarAsync<int>(new CommandDefinition(
            "INSERT INTO blocos (nome) VALUES (@nome) RETURNING id", new { nome }, cancellationToken: cancellationToken));
    }

    public async Task<bool> AtualizarAsync(int id, string nome, CancellationToken cancellationToken)
    {
        var connection = await database.OpenConnectionAsync(cancellationToken);

        const string sql = @"
            UPDATE blocos
               SET nome = @nome
             WHERE id = @id";

        var command = new CommandDefinition(sql, cancellationToken: cancellationToken);

        return await connection.ExecuteAsync(command) > 0;
    }

    public async Task<bool> ExcluirAsync(int id, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);
        return await connection.ExecuteAsync(new CommandDefinition(
            "DELETE FROM blocos WHERE id = @id", new { id }, cancellationToken: cancellationToken)) > 0;
    }
}