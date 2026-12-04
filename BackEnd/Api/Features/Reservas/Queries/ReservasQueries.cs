using Api.Common;
using Api.Features.Reservas.Response;
using CSharpFunctionalExtensions;
using Dapper;
using Npgsql;

namespace Api.Features.Reservas.Queries;

public class ReservasQueries(NpgsqlDataSource database) : IReservasQueries
{
    public async Task<Result<IEnumerable<ReservaResponse>, Error>> ListarAsync(int? salaId, DateOnly? de, DateOnly? ate, CancellationToken cancellationToken)
    {
        var inicio = de ?? Horario.HojeBrasil();
        var fim = ate ?? inicio.AddDays(7);
        if (fim < inicio)
            return Error.Validation("A data final deve ser depois da inicial.");
        if (fim.DayNumber - inicio.DayNumber > 31)
            return Error.Validation("Período máximo de consulta é 31 dias.");

        // Os dois dias são inclusivos: vai até 00:00 (Brasília) do dia seguinte a "ate".
        var deUtc = Horario.InicioDoDiaUtc(inicio);
        var ateUtc = Horario.InicioDoDiaUtc(fim.AddDays(1));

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
             WHERE (@salaId::int IS NULL OR r.sala_id = @salaId)
               AND r.inicio < @ateUtc
               AND r.fim > @deUtc
             ORDER BY r.inicio";

        var command = new CommandDefinition(sql, new { salaId, deUtc, ateUtc }, cancellationToken: cancellationToken);

        var reservas = await connection.QueryAsync<ReservaRow>(command);
        return Result.Success<IEnumerable<ReservaResponse>, Error>(reservas.Select(r => r.ToResponse()).ToList());
    }

    public async Task<IEnumerable<ReservaResponse>> ListarDoUsuarioAsync(int usuarioId, CancellationToken cancellationToken)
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
             WHERE r.usuario_id = @usuarioId
               AND r.fim > now()
             ORDER BY r.inicio";

        var command = new CommandDefinition(sql, new { usuarioId }, cancellationToken: cancellationToken);

        var reservas = await connection.QueryAsync<ReservaRow>(command);
        return reservas.Select(r => r.ToResponse()).ToList();
    }
}
