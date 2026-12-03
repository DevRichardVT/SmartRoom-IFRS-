using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Api.Tests.Infra;

namespace Api.Tests.Features;

[Collection("api")]
public class SalasTests(ApiFactory factory)
{
    static string Nome() => "T" + Guid.NewGuid().ToString("N")[..12];

    async Task<int> BlocoIdAsync(string nome) =>
        (await (await factory.CreateClient().GetAsync("/api/blocos")).LerJsonAsync()).GetProperty("data")
            .EnumerateArray().Single(b => b.GetProperty("nome").GetString() == nome).GetProperty("id").GetInt32();

    // Salas criadas vão num bloco novo: BlocosTests exige 17 salas em A, B e C.
    async Task<int> NovoBlocoAsync(HttpClient admin) =>
        (await (await admin.PostAsJsonAsync("/api/blocos", new { nome = Nome() })).LerJsonAsync()).GetProperty("data").GetInt32();

    async Task<List<JsonElement>> ListarAsync(string query) =>
        (await (await factory.CreateClient().GetAsync("/api/salas" + query)).LerJsonAsync()).GetProperty("data").EnumerateArray().ToList();

    [Fact]
    public async Task Listar_tipo_LabQuimica_retorna_4()
    {
        var c = await BlocoIdAsync("Bloco C");
        Assert.Equal(4, (await ListarAsync($"?blocoId={c}&tipo=LabQuimica")).Count);
    }

    [Fact]
    public async Task Listar_blocoC_retorna_17()
    {
        var c = await BlocoIdAsync("Bloco C");
        Assert.Equal(17, (await ListarAsync($"?blocoId={c}")).Count);
    }

    [Fact]
    public async Task Listar_sem_filtro_retorna_ao_menos_51() =>
        Assert.True((await ListarAsync("")).Count >= 51);

    [Fact]
    public async Task Obter_inexistente_404()
    {
        var r = await factory.CreateClient().GetAsync("/api/salas/999999");
        Assert.Equal(HttpStatusCode.NotFound, r.StatusCode);
        Assert.Equal("Sala não encontrada.", (await r.LerJsonAsync()).GetProperty("title").GetString());
    }

    [Fact]
    public async Task Criar_capacidade_zero_400_errors_capacidade()
    {
        var c = await factory.LoginComoAdminAsync();
        var r = await c.PostAsJsonAsync("/api/salas", new { blocoId = await BlocoIdAsync("Bloco A"), nome = Nome(), tipo = "SalaAula", capacidade = 0 });
        Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
        Assert.Contains("A capacidade deve ser entre 1 e 500.", (await r.LerJsonAsync()).GetProperty("errors").GetProperty("capacidade").EnumerateArray().Select(e => e.GetString()));
    }

    [Fact]
    public async Task Criar_bloco_inexistente_404()
    {
        var c = await factory.LoginComoAdminAsync();
        var r = await c.PostAsJsonAsync("/api/salas", new { blocoId = 999999, nome = Nome(), tipo = "SalaAula", capacidade = 30 });
        Assert.Equal(HttpStatusCode.NotFound, r.StatusCode);
        Assert.Equal("Bloco não encontrado.", (await r.LerJsonAsync()).GetProperty("title").GetString());
    }

    [Fact]
    public async Task Criar_nome_repetido_no_bloco_409()
    {
        var c = await factory.LoginComoAdminAsync();
        var r = await c.PostAsJsonAsync("/api/salas", new { blocoId = await BlocoIdAsync("Bloco C"), nome = "C01", tipo = "SalaAula", capacidade = 30 });
        Assert.Equal(HttpStatusCode.Conflict, r.StatusCode);
        Assert.Equal("Já existe uma sala com esse nome neste bloco.", (await r.LerJsonAsync()).GetProperty("title").GetString());
    }

    [Fact]
    public async Task Criar_como_admin_201_e_aparece_no_get()
    {
        var c = await factory.LoginComoAdminAsync();
        var nome = Nome();
        var r = await c.PostAsJsonAsync("/api/salas", new { blocoId = await NovoBlocoAsync(c), nome, tipo = "LabInformatica", capacidade = 25 });
        Assert.Equal(HttpStatusCode.Created, r.StatusCode);
        var id = (await r.LerJsonAsync()).GetProperty("data").GetInt32();
        var sala = (await (await factory.CreateClient().GetAsync($"/api/salas/{id}")).LerJsonAsync()).GetProperty("data");
        Assert.Equal(nome, sala.GetProperty("nome").GetString());
        Assert.Equal("LabInformatica", sala.GetProperty("tipo").GetString());
        Assert.False(string.IsNullOrEmpty(sala.GetProperty("bloco").GetString()));
    }

    [Fact]
    public async Task Desativar_sala_200_e_get_mostra_ativa_false()
    {
        var c = await factory.LoginComoAdminAsync();
        var blocoId = await NovoBlocoAsync(c);
        var nome = Nome();
        var id = (await (await c.PostAsJsonAsync("/api/salas", new { blocoId, nome, tipo = "SalaAula", capacidade = 30 })).LerJsonAsync()).GetProperty("data").GetInt32();
        var r = await c.PutAsJsonAsync($"/api/salas/{id}", new { blocoId, nome, tipo = "SalaAula", capacidade = 30, ativa = false });
        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
        var sala = (await (await factory.CreateClient().GetAsync($"/api/salas/{id}")).LerJsonAsync()).GetProperty("data");
        Assert.False(sala.GetProperty("ativa").GetBoolean());
    }

    [Fact]
    public async Task Criar_como_professor_403()
    {
        var c = await factory.CriarProfessorELogarAsync($"prof.salas.{Guid.NewGuid():N}@teste.com");
        var r = await c.PostAsJsonAsync("/api/salas", new { blocoId = 1, nome = Nome(), tipo = "SalaAula", capacidade = 30 });
        Assert.Equal(HttpStatusCode.Forbidden, r.StatusCode);
    }
}
