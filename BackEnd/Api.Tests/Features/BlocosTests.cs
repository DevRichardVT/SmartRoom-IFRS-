using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Api.Tests.Infra;

namespace Api.Tests.Features;

[Collection("api")]
public class BlocosTests(ApiFactory factory)
{
    static string Nome() => "T" + Guid.NewGuid().ToString("N")[..12];

    async Task<JsonElement> ListarAsync() =>
        (await (await factory.CreateClient().GetAsync("/api/blocos")).LerJsonAsync()).GetProperty("data");

    [Fact]
    public async Task Listar_e_publico_e_retorna_3_blocos_com_17_salas()
    {
        var r = await factory.CreateClient().GetAsync("/api/blocos");
        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
        var data = (await r.LerJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        foreach (var n in new[] { "Bloco A", "Bloco B", "Bloco C" })
            Assert.Equal(17, data.Single(b => b.GetProperty("nome").GetString() == n).GetProperty("quantidadeSalas").GetInt32());
    }

    [Fact]
    public async Task Criar_sem_token_401() =>
        Assert.Equal(HttpStatusCode.Unauthorized, (await factory.CreateClient().PostAsJsonAsync("/api/blocos", new { nome = Nome() })).StatusCode);

    [Fact]
    public async Task Criar_como_professor_403()
    {
        var c = await factory.CriarProfessorELogarAsync($"prof.blocos.{Guid.NewGuid():N}@teste.com");
        Assert.Equal(HttpStatusCode.Forbidden, (await c.PostAsJsonAsync("/api/blocos", new { nome = Nome() })).StatusCode);
    }

    [Fact]
    public async Task Criar_como_admin_201()
    {
        var c = await factory.LoginComoAdminAsync();
        var r = await c.PostAsJsonAsync("/api/blocos", new { nome = Nome() });
        Assert.Equal(HttpStatusCode.Created, r.StatusCode);
        var j = await r.LerJsonAsync();
        Assert.Equal("Bloco criado.", j.GetProperty("message").GetString());
        Assert.True(j.GetProperty("data").GetInt32() > 0);
    }

    [Fact]
    public async Task Criar_nome_duplicado_409()
    {
        var c = await factory.LoginComoAdminAsync();
        var r = await c.PostAsJsonAsync("/api/blocos", new { nome = "Bloco A" });
        Assert.Equal(HttpStatusCode.Conflict, r.StatusCode);
        Assert.Equal("Já existe um bloco com esse nome.", (await r.LerJsonAsync()).GetProperty("title").GetString());
    }

    [Fact]
    public async Task Criar_nome_vazio_400_em_portugues()
    {
        var c = await factory.LoginComoAdminAsync();
        var r = await c.PostAsJsonAsync("/api/blocos", new { nome = "" });
        Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
        Assert.Contains("Informe o nome.", (await r.LerJsonAsync()).GetProperty("errors").GetProperty("nome").EnumerateArray().Select(e => e.GetString()));
    }

    [Fact]
    public async Task Atualizar_inexistente_404()
    {
        var c = await factory.LoginComoAdminAsync();
        Assert.Equal(HttpStatusCode.NotFound, (await c.PutAsJsonAsync("/api/blocos/999999", new { nome = Nome() })).StatusCode);
    }

    [Fact]
    public async Task Excluir_bloco_com_salas_409()
    {
        var c = await factory.LoginComoAdminAsync();
        var id = (await ListarAsync()).EnumerateArray().Single(b => b.GetProperty("nome").GetString() == "Bloco A").GetProperty("id").GetInt32();
        var r = await c.DeleteAsync($"/api/blocos/{id}");
        Assert.Equal(HttpStatusCode.Conflict, r.StatusCode);
        Assert.Equal("Bloco possui salas e não pode ser excluído.", (await r.LerJsonAsync()).GetProperty("title").GetString());
    }

    [Fact]
    public async Task Excluir_bloco_vazio_200()
    {
        var c = await factory.LoginComoAdminAsync();
        var id = (await (await c.PostAsJsonAsync("/api/blocos", new { nome = Nome() })).LerJsonAsync()).GetProperty("data").GetInt32();
        var r = await c.DeleteAsync($"/api/blocos/{id}");
        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
        Assert.Equal("Bloco excluído.", (await r.LerJsonAsync()).GetProperty("message").GetString());
    }
}
