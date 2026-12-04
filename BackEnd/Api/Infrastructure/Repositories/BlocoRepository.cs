using Api.Features.Abstractions;
using Dapper;
using Npgsql;

namespace Api.Infrastructure.Repositories;

public sealed class BlocoRepository(NpgsqlDataSource database) : IBlocoRepository
{
    public async Task<int> InserirAsync(string nome, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);

        const string sql = @"
            INSERT INTO blocos (nome)
            VALUES (@nome)
            RETURNING id";

        var command = new CommandDefinition(sql, new { nome }, cancellationToken: cancellationToken);

        return await connection.ExecuteScalarAsync<int>(command);
    }

    public async Task<bool> AtualizarAsync(int id, string nome, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);

        const string sql = @"
            UPDATE blocos
               SET nome = @nome
             WHERE id = @id";

        var command = new CommandDefinition(sql, new { id, nome }, cancellationToken: cancellationToken);

        return await connection.ExecuteAsync(command) > 0;
    }

    public async Task<bool> ExcluirAsync(int id, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);

        const string sql = @"
            DELETE FROM blocos
             WHERE id = @id";

        var command = new CommandDefinition(sql, new { id }, cancellationToken: cancellationToken);

        return await connection.ExecuteAsync(command) > 0;
    }
}
