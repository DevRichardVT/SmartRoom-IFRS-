using Api.Common;
using Dapper;
using Npgsql;

namespace Api.Features.Reservas;

public interface IReservaRepository
{
    Task<IReadOnlyList<ReservaResponse>> ListarAsync(int? salaId, DateTime deUtc, DateTime ateUtc, CancellationToken ct);
    Task<IReadOnlyList<ReservaResponse>> ListarDoUsuarioAsync(int usuarioId, CancellationToken ct);
    Task<int> InserirAsync(int salaId, int usuarioId, DateTime inicioUtc, DateTime fimUtc, string finalidade, CancellationToken ct);
    Task<ReservaResponse?> ObterPorIdAsync(int id, CancellationToken ct);
    Task<bool> AtualizarAsync(int id, int salaId, DateTime inicioUtc, DateTime fimUtc, string finalidade, CancellationToken ct);
    Task<bool> ExcluirAsync(int id, CancellationToken ct);
}

public sealed class ReservaRepository(NpgsqlDataSource db) : IReservaRepository
{
    const string Select =
        "SELECT r.id, r.sala_id, s.nome AS sala, b.nome AS bloco, r.usuario_id, u.nome AS professor, r.inicio, r.fim, r.finalidade " +
        "FROM reservas r JOIN salas s ON s.id = r.sala_id JOIN blocos b ON b.id = s.bloco_id JOIN usuarios u ON u.id = r.usuario_id";

    sealed record ReservaRow(int Id, int SalaId, string Sala, string Bloco, int UsuarioId, string Professor,
        DateTime Inicio, DateTime Fim, string Finalidade)
    {
        public ReservaResponse ToResponse() => new(Id, SalaId, Sala, Bloco, UsuarioId, Professor,
            Horario.ParaBrasil(Inicio), Horario.ParaBrasil(Fim), Finalidade);
    }

    public async Task<IReadOnlyList<ReservaResponse>> ListarAsync(int? salaId, DateTime deUtc, DateTime ateUtc, CancellationToken ct)
    {
        await using var con = await db.OpenConnectionAsync(ct);
        return (await con.QueryAsync<ReservaRow>(new CommandDefinition(
            Select + " WHERE (@salaId::int IS NULL OR r.sala_id = @salaId) AND r.inicio < @ateUtc AND r.fim > @deUtc ORDER BY r.inicio",
            new { salaId, deUtc, ateUtc }, cancellationToken: ct))).Select(r => r.ToResponse()).ToList();
    }

    public async Task<IReadOnlyList<ReservaResponse>> ListarDoUsuarioAsync(int usuarioId, CancellationToken ct)
    {
        await using var con = await db.OpenConnectionAsync(ct);
        return (await con.QueryAsync<ReservaRow>(new CommandDefinition(
            Select + " WHERE r.usuario_id = @usuarioId AND r.fim > now() ORDER BY r.inicio",
            new { usuarioId }, cancellationToken: ct))).Select(r => r.ToResponse()).ToList();
    }

    public async Task<int> InserirAsync(int salaId, int usuarioId, DateTime inicioUtc, DateTime fimUtc, string finalidade, CancellationToken ct)
    {
        await using var con = await db.OpenConnectionAsync(ct);
        return await con.ExecuteScalarAsync<int>(new CommandDefinition(
            "INSERT INTO reservas (sala_id, usuario_id, inicio, fim, finalidade) VALUES (@salaId, @usuarioId, @inicioUtc, @fimUtc, @finalidade) RETURNING id",
            new { salaId, usuarioId, inicioUtc, fimUtc, finalidade }, cancellationToken: ct));
    }

    public async Task<ReservaResponse?> ObterPorIdAsync(int id, CancellationToken ct)
    {
        await using var con = await db.OpenConnectionAsync(ct);
        return (await con.QuerySingleOrDefaultAsync<ReservaRow>(new CommandDefinition(
            Select + " WHERE r.id = @id", new { id }, cancellationToken: ct)))?.ToResponse();
    }

    public async Task<bool> AtualizarAsync(int id, int salaId, DateTime inicioUtc, DateTime fimUtc, string finalidade, CancellationToken ct)
    {
        await using var con = await db.OpenConnectionAsync(ct);
        return await con.ExecuteAsync(new CommandDefinition(
            "UPDATE reservas SET sala_id = @salaId, inicio = @inicioUtc, fim = @fimUtc, finalidade = @finalidade WHERE id = @id",
            new { id, salaId, inicioUtc, fimUtc, finalidade }, cancellationToken: ct)) > 0;
    }

    public async Task<bool> ExcluirAsync(int id, CancellationToken ct)
    {
        await using var con = await db.OpenConnectionAsync(ct);
        return await con.ExecuteAsync(new CommandDefinition(
            "DELETE FROM reservas WHERE id = @id", new { id }, cancellationToken: ct)) > 0;
    }
}
