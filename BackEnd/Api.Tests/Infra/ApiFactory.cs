using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Npgsql;

namespace Api.Tests.Infra;

public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public string ConnectionString { get; } = Environment.GetEnvironmentVariable("SMARTROOM_TEST_DB")
        ?? "Host=localhost;Port=5432;Database=smartroom_test;Username=postgres;Password=senha123";

    // UseSetting (e não ConfigureAppConfiguration) porque o Program lê a config antes do Build.
    protected override void ConfigureWebHost(IWebHostBuilder b)
    {
        b.UseEnvironment("Testing");
        b.UseSetting("ConnectionStrings:SmartRoom", ConnectionString);
        b.UseSetting("Jwt:Key", "chave-de-teste-com-mais-de-32-caracteres!!");
        b.UseSetting("Admin:Email", "admin@teste.com");
        b.UseSetting("Admin:Senha", "Admin@12345");
    }

    public async Task InitializeAsync()
    {
        var database = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(database.FullName, "database", "schema.sql")))
            database = database.Parent ?? throw new DirectoryNotFoundException("Pasta database/schema.sql não encontrada.");

        await using var connection = await AbrirConexaoAsync();
        var sql = "DROP SCHEMA public CASCADE; CREATE SCHEMA public;\n"
            + await File.ReadAllTextAsync(Path.Combine(database.FullName, "database", "schema.sql")) + "\n"
            + await File.ReadAllTextAsync(Path.Combine(database.FullName, "database", "seed.sql"));
        await using var command = new NpgsqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    public async Task<NpgsqlConnection> AbrirConexaoAsync()
    {
        var connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync();
        return connection;
    }

    Task IAsyncLifetime.DisposeAsync() => base.DisposeAsync().AsTask();
}
