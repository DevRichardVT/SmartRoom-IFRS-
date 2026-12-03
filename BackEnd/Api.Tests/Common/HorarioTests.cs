using Api.Common;

namespace Api.Tests.Common;

public class HorarioTests
{
    [Fact]
    public void ParaBrasil_converte_utc_para_menos_3()
    {
        var r = Horario.ParaBrasil(new DateTime(2026, 12, 10, 22, 0, 0, DateTimeKind.Utc));
        Assert.Equal(new DateTimeOffset(2026, 12, 10, 19, 0, 0, TimeSpan.FromHours(-3)), r);
        Assert.Equal(TimeSpan.FromHours(-3), r.Offset);
    }

    [Fact]
    public void DataBrasil_de_madrugada_utc_e_o_dia_anterior()
    {
        Assert.Equal(new DateOnly(2026, 12, 10), Horario.DataBrasil(DateTimeOffset.Parse("2026-12-11T01:30Z")));
    }
}
