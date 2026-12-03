using Dapper;

namespace Api.Tests.Infra;

[Collection("api")]
public class BancoTests(ApiFactory factory)
{
    [Fact]
    public async Task Seed_tem_ao_menos_51_salas()
    {
        await using var connection = await factory.AbrirConexaoAsync();
        Assert.True(await connection.ExecuteScalarAsync<long>("SELECT count(*) FROM salas") >= 51); // >=: testes de salas criam novas
    }

    [Fact]
    public async Task Bloco_C_tem_6_labs_informatica_e_4_quimica()
    {
        await using var connection = await factory.AbrirConexaoAsync();
        var porTipo = (await connection.QueryAsync<(string Tipo, long Total)>(
            """
            SELECT s.tipo, count(*) FROM salas s JOIN blocos b ON b.id = s.bloco_id
            WHERE b.nome = 'Bloco C' GROUP BY s.tipo
            """)).ToDictionary(x => x.Tipo, x => x.Total);
        Assert.Equal(6, porTipo["LabInformatica"]);
        Assert.Equal(4, porTipo["LabQuimica"]);
    }

    [Fact]
    public async Task Rota_inexistente_retorna_404()
    {
        var resposta = await factory.CreateClient().GetAsync("/api/nada");
        Assert.Equal(System.Net.HttpStatusCode.NotFound, resposta.StatusCode);
    }
}
