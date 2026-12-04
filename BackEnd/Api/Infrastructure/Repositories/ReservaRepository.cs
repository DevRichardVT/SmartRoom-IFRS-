using Api.Features.Abstractions;
using Api.Features.Reservas.Response;
using Dapper;
using Npgsql;

namespace Api.Infrastructure.Repositories;

public sealed class ReservaRepository(NpgsqlDataSource database) : IReservaRepository
{
    public async Task<int> InserirAsync(int salaId, int usuarioId, DateTime inicioUtc, DateTime fimUtc, string finalidade, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);

        const string sql = @"
            INSERT INTO reservas (sala_id, usuario_id, inicio, fim, finalidade)
            VALUES (@salaId, @usuarioId, @inicioUtc, @fimUtc, @finalidade)
            RETURNING id";

        var command = new CommandDefinition(sql, new { salaId, usuarioId, inicioUtc, fimUtc, finalidade }, cancellationToken: cancellationToken);

        return await connection.ExecuteScalarAsync<int>(command);
    }

    public async Task<ReservaResponse?> ObterPorIdAsync(int id, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);

        const string sql = @"
            SELECT r.id,
                   r.sala_id,
                   s.nome AS sala,
                   b.nome AS bloco,
                   r.usuario_id,
                   u.nome AS professor,
                   r.inicio,
                   r.fim,
                   r.finalidade
              FROM reservas r
              JOIN salas s ON s.id = r.sala_id
              JOIN blocos b ON b.id = s.bloco_id
              JOIN usuarios u ON u.id = r.usuario_id
             WHERE r.id = @id";

        var command = new CommandDefinition(sql, new { id }, cancellationToken: cancellationToken);

        var reserva = await connection.QuerySingleOrDefaultAsync<ReservaRow>(command);
        return reserva?.ToResponse();
    }

    public async Task<bool> AtualizarAsync(int id, int salaId, DateTime inicioUtc, DateTime fimUtc, string finalidade, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);

        const string sql = @"
            UPDATE reservas
               SET sala_id    = @salaId,
                   inicio     = @inicioUtc,
                   fim        = @fimUtc,
                   finalidade = @finalidade
             WHERE id = @id";

        var command = new CommandDefinition(sql, new { id, salaId, inicioUtc, fimUtc, finalidade }, cancellationToken: cancellationToken);

        return await connection.ExecuteAsync(command) > 0;
    }

    public async Task<bool> ExcluirAsync(int id, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);

        const string sql = @"
            DELETE FROM reservas
             WHERE id = @id";

        var command = new CommandDefinition(sql, new { id }, cancellationToken: cancellationToken);

        return await connection.ExecuteAsync(command) > 0;
    }
}
