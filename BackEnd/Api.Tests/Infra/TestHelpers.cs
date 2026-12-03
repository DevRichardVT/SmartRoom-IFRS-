using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Dapper;

namespace Api.Tests.Infra;

public static class TestHelpers
{
    public static async Task<JsonElement> LerJsonAsync(this HttpResponseMessage r) =>
        (await r.Content.ReadFromJsonAsync<JsonElement>());

    public static async Task<HttpClient> LoginComoAdminAsync(this ApiFactory f) =>
        await f.LogarAsync("admin@teste.com", "Admin@12345");

    public static async Task<HttpClient> CriarProfessorELogarAsync(this ApiFactory f, string email)
    {
        await f.InserirUsuarioAsync(email, true);
        return await f.LogarAsync(email, "Prof@12345");
    }

    public static async Task InserirUsuarioAsync(this ApiFactory f, string email, bool ativo)
    {
        await using var connection = await f.AbrirConexaoAsync();
        await connection.ExecuteAsync(
            "INSERT INTO usuarios (nome, email, senha_hash, perfil, ativo) VALUES ('Professor Teste', @email, @hash, 'Professor', @ativo)",
            new { email, hash = BCrypt.Net.BCrypt.HashPassword("Prof@12345"), ativo });
    }

    static async Task<HttpClient> LogarAsync(this ApiFactory f, string email, string senha)
    {
        var client = f.CreateClient();
        var resp = await client.PostAsJsonAsync("/api/auth/login", new { email, senha });
        resp.EnsureSuccessStatusCode();
        var token = (await resp.LerJsonAsync()).GetProperty("data").GetProperty("token").GetString();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }
}
