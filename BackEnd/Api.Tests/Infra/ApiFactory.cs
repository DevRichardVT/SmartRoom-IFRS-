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
        var db = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(db.FullName, "db", "schema.sql")))
            db = db.Parent ?? throw new DirectoryNotFoundException("Pasta db/schema.sql não encontrada.");

        await using var con = await AbrirConexaoAsync();
        var sql = "DROP SCHEMA public CASCADE; CREATE SCHEMA public;\n"
            + await File.ReadAllTextAsync(Path.Combine(db.FullName, "db", "schema.sql")) + "\n"
            + await File.ReadAllTextAsync(Path.Combine(db.FullName, "db", "seed.sql"));
        await using var cmd = new NpgsqlCommand(sql, con);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<NpgsqlConnection> AbrirConexaoAsync()
    {
        var con = new NpgsqlConnection(ConnectionString);
        await con.OpenAsync();
        return con;
    }

    Task IAsyncLifetime.DisposeAsync() => base.DisposeAsync().AsTask();
}
