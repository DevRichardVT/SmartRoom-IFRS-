using System.Net;
using System.Net.Http.Json;
using Api.Tests.Infra;

namespace Api.Tests.Features;

[Collection("api")]
public class AuthTests(ApiFactory factory)
{
    HttpClient Client => factory.CreateClient();

    [Fact]
    public async Task Login_admin_semeado_retorna_token()
    {
        var r = await Client.PostAsJsonAsync("/api/auth/login", new { email = "admin@teste.com", senha = "Admin@12345" });
        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
        var j = await r.LerJsonAsync();
        Assert.False(string.IsNullOrEmpty(j.GetProperty("data").GetProperty("token").GetString()));
        Assert.Equal("Admin", j.GetProperty("data").GetProperty("perfil").GetString());
        Assert.Equal("Login realizado.", j.GetProperty("message").GetString());
    }

    [Fact]
    public async Task Login_email_em_maiusculas_funciona()
    {
        var r = await Client.PostAsJsonAsync("/api/auth/login", new { email = "ADMIN@TESTE.COM", senha = "Admin@12345" });
        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
    }

    [Fact]
    public async Task Senha_errada_retorna_401_com_mensagem()
    {
        var r = await Client.PostAsJsonAsync("/api/auth/login", new { email = "admin@teste.com", senha = "errada" });
        Assert.Equal(HttpStatusCode.Unauthorized, r.StatusCode);
        Assert.Equal("Email ou senha inválidos.", (await r.LerJsonAsync()).GetProperty("title").GetString());
    }

    [Fact]
    public async Task Usuario_inativo_retorna_401()
    {
        await factory.InserirUsuarioAsync("inativo.auth@teste.com", false);
        var r = await Client.PostAsJsonAsync("/api/auth/login", new { email = "inativo.auth@teste.com", senha = "Prof@12345" });
        Assert.Equal(HttpStatusCode.Unauthorized, r.StatusCode);
    }

    [Fact]
    public async Task Email_invalido_retorna_400_com_errors_email()
    {
        var r = await Client.PostAsJsonAsync("/api/auth/login", new { email = "abc", senha = "x" });
        Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
        Assert.True((await r.LerJsonAsync()).GetProperty("errors").TryGetProperty("email", out _));
    }

    [Fact]
    public async Task Email_ausente_retorna_400_em_portugues()
    {
        var r = await Client.PostAsJsonAsync("/api/auth/login", new { senha = "x" });
        Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
        var msgs = (await r.LerJsonAsync()).GetProperty("errors").GetProperty("email").EnumerateArray().Select(e => e.GetString());
        Assert.Contains("Informe o email.", msgs);
    }
}
