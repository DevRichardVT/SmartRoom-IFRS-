using System.Net;
using System.Net.Http.Json;
using Api.Common;
using Api.Tests.Infra;

namespace Api.Tests.Features;

[Collection("api")]
public class ReservasCriarTests(ApiFactory factory)
{
    // Cada teste usa um dia diferente (N >= 30) para não colidir na mesma sala.
    static DateTimeOffset Em(int dias, int hora, int minuto = 0) =>
        new(Horario.HojeBrasil().AddDays(dias).ToDateTime(new TimeOnly(hora, minuto)), TimeSpan.FromHours(-3));

    static string Dia(int dias) => Horario.HojeBrasil().AddDays(dias).ToString("yyyy-MM-dd");

    Task<HttpClient> ProfessorAsync() => factory.CriarProfessorELogarAsync($"prof.reservas.{Guid.NewGuid():N}@teste.com");

    async Task<int> SalaA05Async() =>
        (await (await factory.CreateClient().GetAsync("/api/salas")).LerJsonAsync()).GetProperty("data")
            .EnumerateArray().Single(s => s.GetProperty("nome").GetString() == "A05").GetProperty("id").GetInt32();

    static Task<HttpResponseMessage> ReservarAsync(HttpClient c, int salaId, DateTimeOffset inicio, DateTimeOffset fim, string finalidade = "Aula de redes") =>
        c.PostAsJsonAsync("/api/reservas", new { salaId, inicio, fim, finalidade });

    static async Task<string?> TitleAsync(HttpResponseMessage r) => (await r.LerJsonAsync()).GetProperty("title").GetString();

    static async Task<IEnumerable<string?>> ErrosAsync(HttpResponseMessage r, string campo) =>
        (await r.LerJsonAsync()).GetProperty("errors").GetProperty(campo).EnumerateArray().Select(e => e.GetString());

    [Fact]
    public async Task Criar_como_professor_201_e_aparece_na_consulta_publica()
    {
        var sala = await SalaA05Async();
        var r = await ReservarAsync(await ProfessorAsync(), sala, Em(30, 19), Em(30, 20));
        Assert.Equal(HttpStatusCode.Created, r.StatusCode);
        var json = await r.LerJsonAsync();
        Assert.Equal("Reserva criada.", json.GetProperty("message").GetString());
        var id = json.GetProperty("data").GetInt32();

        var lista = (await (await factory.CreateClient().GetAsync($"/api/reservas?salaId={sala}&de={Dia(30)}&ate={Dia(30)}")).LerJsonAsync())
            .GetProperty("data").EnumerateArray().ToList();
        var item = lista.Single(x => x.GetProperty("id").GetInt32() == id);
        Assert.Equal("Professor Teste", item.GetProperty("professor").GetString());
        Assert.EndsWith("-03:00", item.GetProperty("inicio").GetString());
        Assert.Equal("A05", item.GetProperty("sala").GetString());
    }

    [Fact]
    public async Task Criar_sem_token_401()
    {
        var r = await ReservarAsync(factory.CreateClient(), await SalaA05Async(), Em(41, 19), Em(41, 20));
        Assert.Equal(HttpStatusCode.Unauthorized, r.StatusCode);
    }

    [Fact]
    public async Task Sobreposta_409()
    {
        var sala = await SalaA05Async();
        var c = await ProfessorAsync();
        Assert.Equal(HttpStatusCode.Created, (await ReservarAsync(c, sala, Em(31, 19), Em(31, 20))).StatusCode);
        var r = await ReservarAsync(c, sala, Em(31, 19, 30), Em(31, 20, 30));
        Assert.Equal(HttpStatusCode.Conflict, r.StatusCode);
        Assert.Equal("Sala já reservada nesse horário.", await TitleAsync(r));
    }

    [Fact]
    public async Task Encostadas_ambas_201()
    {
        var sala = await SalaA05Async();
        var c = await ProfessorAsync();
        Assert.Equal(HttpStatusCode.Created, (await ReservarAsync(c, sala, Em(32, 19), Em(32, 20))).StatusCode);
        Assert.Equal(HttpStatusCode.Created, (await ReservarAsync(c, sala, Em(32, 20), Em(32, 21))).StatusCode);
    }

    [Fact]
    public async Task Noturna_19h_23h_aceita()
    {
        var r = await ReservarAsync(await ProfessorAsync(), await SalaA05Async(), Em(33, 19), Em(33, 23));
        Assert.Equal(HttpStatusCode.Created, r.StatusCode);
    }

    [Fact]
    public async Task Passado_400()
    {
        var r = await ReservarAsync(await ProfessorAsync(), await SalaA05Async(), Em(-1, 19), Em(-1, 20));
        Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
        Assert.Contains("A reserva deve começar no futuro.", await ErrosAsync(r, "inicio"));
    }

    [Fact]
    public async Task Fim_antes_do_inicio_400()
    {
        var r = await ReservarAsync(await ProfessorAsync(), await SalaA05Async(), Em(34, 20), Em(34, 19));
        Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
        Assert.Contains("O fim deve ser depois do início.", await ErrosAsync(r, "fim"));
    }

    [Fact]
    public async Task Dias_diferentes_400()
    {
        var r = await ReservarAsync(await ProfessorAsync(), await SalaA05Async(), Em(35, 22), Em(36, 1));
        Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
        Assert.Contains("A reserva deve começar e terminar no mesmo dia.", await ErrosAsync(r, "fim"));
    }

    [Fact]
    public async Task Mais_de_12h_400()
    {
        var r = await ReservarAsync(await ProfessorAsync(), await SalaA05Async(), Em(36, 7), Em(36, 20));
        Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
        Assert.Contains("A reserva pode durar no máximo 12 horas.", await ErrosAsync(r, "fim"));
    }

    [Fact]
    public async Task Finalidade_curta_400()
    {
        var r = await ReservarAsync(await ProfessorAsync(), await SalaA05Async(), Em(37, 19), Em(37, 20), "ab");
        Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
        Assert.Contains("A finalidade deve ter entre 3 e 200 caracteres.", await ErrosAsync(r, "finalidade"));
    }

    [Fact]
    public async Task Sala_desativada_400()
    {
        var admin = await factory.LoginComoAdminAsync();
        var nome = "T" + Guid.NewGuid().ToString("N")[..12];
        var blocoId = (await (await admin.PostAsJsonAsync("/api/blocos", new { nome })).LerJsonAsync()).GetProperty("data").GetInt32();
        var salaId = (await (await admin.PostAsJsonAsync("/api/salas", new { blocoId, nome, tipo = "SalaAula", capacidade = 30 })).LerJsonAsync())
            .GetProperty("data").GetInt32();
        (await admin.PutAsJsonAsync($"/api/salas/{salaId}", new { blocoId, nome, tipo = "SalaAula", capacidade = 30, ativa = false })).EnsureSuccessStatusCode();

        var r = await ReservarAsync(await ProfessorAsync(), salaId, Em(38, 19), Em(38, 20));
        Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
        Assert.Equal("Sala desativada não aceita reservas.", await TitleAsync(r));
    }

    [Fact]
    public async Task Sala_inexistente_404()
    {
        var r = await ReservarAsync(await ProfessorAsync(), 999999, Em(39, 19), Em(39, 20));
        Assert.Equal(HttpStatusCode.NotFound, r.StatusCode);
        Assert.Equal("Sala não encontrada.", await TitleAsync(r));
    }

    [Fact]
    public async Task Consulta_periodo_maior_31_dias_400()
    {
        var r = await factory.CreateClient().GetAsync($"/api/reservas?de={Dia(0)}&ate={Dia(40)}");
        Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
        Assert.Equal("Período máximo de consulta é 31 dias.", await TitleAsync(r));
    }

    [Fact]
    public async Task Minhas_retorna_so_as_do_usuario()
    {
        var sala = await SalaA05Async();
        var p1 = await ProfessorAsync();
        var p2 = await ProfessorAsync();
        var r1 = await ReservarAsync(p1, sala, Em(40, 19), Em(40, 20));
        var r2 = await ReservarAsync(p2, sala, Em(40, 20), Em(40, 21));
        Assert.Equal(HttpStatusCode.Created, r1.StatusCode);
        Assert.Equal(HttpStatusCode.Created, r2.StatusCode);
        var id1 = (await r1.LerJsonAsync()).GetProperty("data").GetInt32();
        var id2 = (await r2.LerJsonAsync()).GetProperty("data").GetInt32();

        var r = await p1.GetAsync("/api/reservas/minhas");
        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
        var minhas = (await r.LerJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var ids = minhas.Select(x => x.GetProperty("id").GetInt32()).ToList();
        Assert.Contains(id1, ids);
        Assert.DoesNotContain(id2, ids);
        var usuarioP1 = minhas.Single(x => x.GetProperty("id").GetInt32() == id1).GetProperty("usuarioId").GetInt32();
        Assert.All(minhas, x => Assert.Equal(usuarioP1, x.GetProperty("usuarioId").GetInt32()));
    }
}
