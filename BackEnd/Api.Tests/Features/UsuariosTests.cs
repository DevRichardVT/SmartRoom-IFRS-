using System.Net;
using System.Net.Http.Json;
using Api.Common;
using Api.Tests.Infra;

namespace Api.Tests.Features;

[Collection("api")]
public class UsuariosTests(ApiFactory factory)
{
    static string Email() => $"usr.{Guid.NewGuid():N}@teste.com";

    static async Task<string?> TitleAsync(HttpResponseMessage r) => (await r.LerJsonAsync()).GetProperty("title").GetString();

    static Task<HttpResponseMessage> CriarAsync(HttpClient c, string email, string senha = "Prof@12345") =>
        c.PostAsJsonAsync("/api/usuarios", new { nome = "Fulano Teste", email, senha, perfil = "Professor" });

    static async Task<int> CriarIdAsync(HttpClient c, string email)
    {
        var r = await CriarAsync(c, email);
        Assert.Equal(HttpStatusCode.Created, r.StatusCode);
        return (await r.LerJsonAsync()).GetProperty("data").GetInt32();
    }

    static async Task<int> IdPorEmailAsync(HttpClient c, string email) =>
        (await (await c.GetAsync("/api/usuarios")).LerJsonAsync()).GetProperty("data").EnumerateArray()
            .Single(u => u.GetProperty("email").GetString() == email).GetProperty("id").GetInt32();

    async Task<HttpResponseMessage> LogarAsync(string email, string senha) =>
        await factory.CreateClient().PostAsJsonAsync("/api/auth/login", new { email, senha });

    [Fact]
    public async Task Listar_como_professor_403()
    {
        var c = await factory.CriarProfessorELogarAsync(Email());
        Assert.Equal(HttpStatusCode.Forbidden, (await c.GetAsync("/api/usuarios")).StatusCode);
    }

    [Fact]
    public async Task Listar_como_admin_200_sem_senhaHash()
    {
        var r = await (await factory.LoginComoAdminAsync()).GetAsync("/api/usuarios");
        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
        var corpo = await r.Content.ReadAsStringAsync();
        Assert.Contains("admin@teste.com", corpo);
        Assert.DoesNotContain("senha", corpo, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Criar_professor_201_e_ele_consegue_logar()
    {
        var email = Email();
        var r = await CriarAsync(await factory.LoginComoAdminAsync(), email);
        Assert.Equal(HttpStatusCode.Created, r.StatusCode);
        Assert.Equal("Usuário criado.", (await r.LerJsonAsync()).GetProperty("message").GetString());
        Assert.Equal(HttpStatusCode.OK, (await LogarAsync(email, "Prof@12345")).StatusCode);
    }

    [Fact]
    public async Task Email_duplicado_com_maiusculas_409()
    {
        var admin = await factory.LoginComoAdminAsync();
        var email = Email();
        await CriarIdAsync(admin, email);
        var r = await CriarAsync(admin, email.ToUpperInvariant());
        Assert.Equal(HttpStatusCode.Conflict, r.StatusCode);
        Assert.Equal("Email já cadastrado.", await TitleAsync(r));
    }

    [Fact]
    public async Task Senha_curta_400()
    {
        var r = await CriarAsync(await factory.LoginComoAdminAsync(), Email(), "curta");
        Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
        Assert.True((await r.LerJsonAsync()).GetProperty("errors").TryGetProperty("senha", out _));
    }

    [Fact]
    public async Task Rebaixar_ultimo_admin_409()
    {
        var admin = await factory.LoginComoAdminAsync();
        var id = await IdPorEmailAsync(admin, "admin@teste.com");
        var r = await admin.PutAsJsonAsync($"/api/usuarios/{id}",
            new { nome = "Administrador", email = "admin@teste.com", perfil = "Professor", ativo = true });
        Assert.Equal(HttpStatusCode.Conflict, r.StatusCode);
        Assert.Equal("Não é possível remover o último administrador.", await TitleAsync(r));
    }

    [Fact]
    public async Task Excluir_a_si_mesmo_400()
    {
        var admin = await factory.LoginComoAdminAsync();
        var r = await admin.DeleteAsync($"/api/usuarios/{await IdPorEmailAsync(admin, "admin@teste.com")}");
        Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
        Assert.Equal("Você não pode excluir o próprio usuário.", await TitleAsync(r));
    }

    [Fact]
    public async Task Desativar_professor_impede_login()
    {
        var admin = await factory.LoginComoAdminAsync();
        var email = Email();
        var id = await CriarIdAsync(admin, email);
        var r = await admin.PutAsJsonAsync($"/api/usuarios/{id}",
            new { nome = "Fulano Teste", email, perfil = "Professor", ativo = false });
        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await LogarAsync(email, "Prof@12345")).StatusCode);
    }

    [Fact]
    public async Task Excluir_professor_sem_reservas_200()
    {
        var admin = await factory.LoginComoAdminAsync();
        var id = await CriarIdAsync(admin, Email());
        var r = await admin.DeleteAsync($"/api/usuarios/{id}");
        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
        Assert.Equal("Usuário excluído.", (await r.LerJsonAsync()).GetProperty("message").GetString());
    }

    [Fact]
    public async Task Excluir_professor_com_reservas_409()
    {
        var admin = await factory.LoginComoAdminAsync();
        var email = Email();
        var id = await CriarIdAsync(admin, email);
        var salaId = (await (await factory.CreateClient().GetAsync("/api/salas")).LerJsonAsync()).GetProperty("data")
            .EnumerateArray().Single(s => s.GetProperty("nome").GetString() == "A09").GetProperty("id").GetInt32();
        // professor criado pela API faz a reserva
        var dono = factory.CreateClient();
        var login = await (await LogarAsync(email, "Prof@12345")).LerJsonAsync();
        dono.DefaultRequestHeaders.Authorization = new("Bearer", login.GetProperty("data").GetProperty("token").GetString());
        var dia = Horario.HojeBrasil().AddDays(80).ToDateTime(new TimeOnly(19, 0));
        var inicio = new DateTimeOffset(dia, TimeSpan.FromHours(-3));
        var res = await dono.PostAsJsonAsync("/api/reservas", new { salaId, inicio, fim = inicio.AddHours(1), finalidade = "Aula" });
        Assert.Equal(HttpStatusCode.Created, res.StatusCode);

        var r = await admin.DeleteAsync($"/api/usuarios/{id}");
        Assert.Equal(HttpStatusCode.Conflict, r.StatusCode);
        Assert.Equal("Usuário possui reservas. Desative-o em vez de excluir.", await TitleAsync(r));
    }

    [Fact]
    public async Task Atualizar_inexistente_404()
    {
        var r = await (await factory.LoginComoAdminAsync()).PutAsJsonAsync("/api/usuarios/999999",
            new { nome = "Fulano Teste", email = Email(), perfil = "Professor", ativo = true });
        Assert.Equal(HttpStatusCode.NotFound, r.StatusCode);
    }
}
