using System.Net;
using System.Net.Http.Json;
using Api.Common;
using Api.Tests.Infra;
using Dapper;

namespace Api.Tests.Features;

[Collection("api")]
public class ReservasAlterarTests(ApiFactory factory)
{
    // Dias 50+ (Task 6 usa 30..41 na A05); cada teste tem seu dia na sala A06, salvo indicação.
    static DateTimeOffset Em(int dias, int hora, int minuto = 0) =>
        new(Horario.HojeBrasil().AddDays(dias).ToDateTime(new TimeOnly(hora, minuto)), TimeSpan.FromHours(-3));

    static string Dia(int dias) => Horario.HojeBrasil().AddDays(dias).ToString("yyyy-MM-dd");

    static string NovoEmail() => $"prof.alterar.{Guid.NewGuid():N}@teste.com";

    Task<HttpClient> ProfessorAsync() => factory.CriarProfessorELogarAsync(NovoEmail());

    async Task<int> SalaAsync(string nome) =>
        (await (await factory.CreateClient().GetAsync("/api/salas")).LerJsonAsync()).GetProperty("data")
            .EnumerateArray().Single(s => s.GetProperty("nome").GetString() == nome).GetProperty("id").GetInt32();

    static Task<HttpResponseMessage> ReservarAsync(HttpClient c, int salaId, DateTimeOffset inicio, DateTimeOffset fim, string finalidade = "Aula de redes") =>
        c.PostAsJsonAsync("/api/reservas", new { salaId, inicio, fim, finalidade });

    static async Task<int> ReservarIdAsync(HttpClient c, int salaId, DateTimeOffset inicio, DateTimeOffset fim)
    {
        var r = await ReservarAsync(c, salaId, inicio, fim);
        Assert.Equal(HttpStatusCode.Created, r.StatusCode);
        return (await r.LerJsonAsync()).GetProperty("data").GetInt32();
    }

    static Task<HttpResponseMessage> AtualizarAsync(HttpClient c, int id, int salaId, DateTimeOffset inicio, DateTimeOffset fim, string finalidade = "Aula alterada") =>
        c.PutAsJsonAsync($"/api/reservas/{id}", new { salaId, inicio, fim, finalidade });

    static async Task<string?> TitleAsync(HttpResponseMessage r) => (await r.LerJsonAsync()).GetProperty("title").GetString();

    async Task<List<System.Text.Json.JsonElement>> ListarAsync(int salaId, int dia) =>
        (await (await factory.CreateClient().GetAsync($"/api/reservas?salaId={salaId}&de={Dia(dia)}&ate={Dia(dia)}")).LerJsonAsync())
            .GetProperty("data").EnumerateArray().ToList();

    [Fact]
    public async Task Dono_atualiza_200()
    {
        var sala = await SalaAsync("A06");
        var c = await ProfessorAsync();
        var id = await ReservarIdAsync(c, sala, Em(50, 19), Em(50, 20));

        var r = await AtualizarAsync(c, id, sala, Em(50, 14), Em(50, 16), "Prova de cálculo");
        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
        Assert.Equal("Reserva atualizada.", (await r.LerJsonAsync()).GetProperty("message").GetString());

        var item = (await ListarAsync(sala, 50)).Single(x => x.GetProperty("id").GetInt32() == id);
        Assert.Equal("Prova de cálculo", item.GetProperty("finalidade").GetString());
        Assert.Equal(Em(50, 14), item.GetProperty("inicio").GetDateTimeOffset());
        Assert.Equal(Em(50, 16), item.GetProperty("fim").GetDateTimeOffset());
    }

    [Fact]
    public async Task Outro_professor_atualiza_403()
    {
        var sala = await SalaAsync("A06");
        var id = await ReservarIdAsync(await ProfessorAsync(), sala, Em(51, 19), Em(51, 20));

        var r = await AtualizarAsync(await ProfessorAsync(), id, sala, Em(51, 19), Em(51, 20));
        Assert.Equal(HttpStatusCode.Forbidden, r.StatusCode);
        Assert.Equal("Você só pode alterar suas próprias reservas.", await TitleAsync(r));
    }

    [Fact]
    public async Task Admin_atualiza_de_outro_200()
    {
        var sala = await SalaAsync("A06");
        var id = await ReservarIdAsync(await ProfessorAsync(), sala, Em(52, 19), Em(52, 20));

        var r = await AtualizarAsync(await factory.LoginComoAdminAsync(), id, sala, Em(52, 8), Em(52, 9));
        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
        var item = (await ListarAsync(sala, 52)).Single(x => x.GetProperty("id").GetInt32() == id);
        Assert.Equal("Professor Teste", item.GetProperty("professor").GetString()); // dono não muda
    }

    [Fact]
    public async Task Atualizar_mantendo_mesmo_horario_nao_conflita_consigo()
    {
        var sala = await SalaAsync("A06");
        var c = await ProfessorAsync();
        var id = await ReservarIdAsync(c, sala, Em(53, 19), Em(53, 20));

        var r = await AtualizarAsync(c, id, sala, Em(53, 19), Em(53, 20), "Nova finalidade");
        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
    }

    [Fact]
    public async Task Atualizar_para_horario_ocupado_409()
    {
        var sala = await SalaAsync("A06");
        var c = await ProfessorAsync();
        await ReservarIdAsync(c, sala, Em(54, 19), Em(54, 20));
        var id2 = await ReservarIdAsync(c, sala, Em(54, 20), Em(54, 21));

        var r = await AtualizarAsync(c, id2, sala, Em(54, 19, 30), Em(54, 20, 30));
        Assert.Equal(HttpStatusCode.Conflict, r.StatusCode);
        Assert.Equal("Sala já reservada nesse horário.", await TitleAsync(r));
    }

    [Fact]
    public async Task Atualizar_inexistente_404()
    {
        var r = await AtualizarAsync(await ProfessorAsync(), 999999, await SalaAsync("A06"), Em(55, 19), Em(55, 20));
        Assert.Equal(HttpStatusCode.NotFound, r.StatusCode);
        Assert.Equal("Reserva não encontrada.", await TitleAsync(r));
    }

    [Fact]
    public async Task Dono_cancela_200_e_some_da_lista()
    {
        var sala = await SalaAsync("A06");
        var c = await ProfessorAsync();
        var id = await ReservarIdAsync(c, sala, Em(56, 19), Em(56, 20));

        var r = await c.DeleteAsync($"/api/reservas/{id}");
        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
        Assert.Equal("Reserva cancelada.", (await r.LerJsonAsync()).GetProperty("message").GetString());
        Assert.DoesNotContain(await ListarAsync(sala, 56), x => x.GetProperty("id").GetInt32() == id);
    }

    [Fact]
    public async Task Outro_professor_cancela_403()
    {
        var sala = await SalaAsync("A06");
        var id = await ReservarIdAsync(await ProfessorAsync(), sala, Em(57, 19), Em(57, 20));

        var r = await (await ProfessorAsync()).DeleteAsync($"/api/reservas/{id}");
        Assert.Equal(HttpStatusCode.Forbidden, r.StatusCode);
        Assert.Equal("Você só pode alterar suas próprias reservas.", await TitleAsync(r));
    }

    [Fact]
    public async Task Reserva_iniciada_nao_altera_400()
    {
        var email = NovoEmail();
        var c = await factory.CriarProfessorELogarAsync(email);
        var sala = await SalaAsync("A08"); // só este teste usa a A08 "agora"
        int id;
        await using (var connection = await factory.AbrirConexaoAsync())
            id = await connection.ExecuteScalarAsync<int>(
                """
                INSERT INTO reservas (sala_id, usuario_id, inicio, fim, finalidade)
                SELECT @sala, id, now() - interval '1 hour', now() + interval '1 hour', 'Em andamento' FROM usuarios WHERE email = @email
                RETURNING id
                """, new { sala, email });

        var r = await AtualizarAsync(c, id, sala, Em(58, 19), Em(58, 20));
        Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
        Assert.Equal("Reserva já iniciada ou encerrada não pode ser alterada.", await TitleAsync(r));

        var d = await c.DeleteAsync($"/api/reservas/{id}");
        Assert.Equal(HttpStatusCode.BadRequest, d.StatusCode);
        Assert.Equal("Reserva já iniciada ou encerrada não pode ser alterada.", await TitleAsync(d));
    }

    [Fact]
    public async Task Duas_reservas_simultaneas_uma_409()
    {
        var sala = await SalaAsync("A07");
        var p1 = await ProfessorAsync();
        var p2 = await ProfessorAsync();

        var respostas = await Task.WhenAll(
            ReservarAsync(p1, sala, Em(60, 19), Em(60, 20)),
            ReservarAsync(p2, sala, Em(60, 19), Em(60, 20)));
        Assert.Equal([201, 409], respostas.Select(r => (int)r.StatusCode).Order());
    }

    [Fact]
    public async Task Excluir_sala_com_reservas_409()
    {
        var admin = await factory.LoginComoAdminAsync();
        var nome = "T" + Guid.NewGuid().ToString("N")[..12];
        var blocoId = (await (await admin.PostAsJsonAsync("/api/blocos", new { nome })).LerJsonAsync()).GetProperty("data").GetInt32();
        var salaId = (await (await admin.PostAsJsonAsync("/api/salas", new { blocoId, nome, tipo = "SalaAula", capacidade = 30 })).LerJsonAsync())
            .GetProperty("data").GetInt32();
        await ReservarIdAsync(admin, salaId, Em(61, 19), Em(61, 20));

        var r = await admin.DeleteAsync($"/api/salas/{salaId}");
        Assert.Equal(HttpStatusCode.Conflict, r.StatusCode);
        Assert.Equal("Sala possui reservas. Desative-a em vez de excluir.", await TitleAsync(r));
    }

    [Fact]
    public async Task Consulta_ate_antes_de_de_400()
    {
        var r = await factory.CreateClient().GetAsync($"/api/reservas?de={Dia(10)}&ate={Dia(5)}");
        Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
        Assert.Equal("A data final deve ser depois da inicial.", await TitleAsync(r));
    }
}
