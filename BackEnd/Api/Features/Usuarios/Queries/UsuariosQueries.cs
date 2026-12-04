using Api.Features.Usuarios.Response;
using Dapper;
using Npgsql;

namespace Api.Features.Usuarios.Queries;

public class UsuariosQueries(NpgsqlDataSource database) : IUsuariosQueries
{
    public async Task<IEnumerable<UsuarioResponse>> ListarAsync(CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenConnectionAsync(cancellationToken);

        const string sql = @"
            SELECT id,
                   nome,
                   email,
                   perfil,
                   ativo
              FROM usuarios
             ORDER BY nome";

        var command = new CommandDefinition(sql, cancellationToken: cancellationToken);

        return await connection.QueryAsync<UsuarioResponse>(command);
    }
}
