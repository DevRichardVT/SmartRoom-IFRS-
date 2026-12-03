namespace Api.Common;

public static class Horario
{
    public static readonly TimeZoneInfo Brasil = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

    public static DateTimeOffset ParaBrasil(DateTime utc) =>
        TimeZoneInfo.ConvertTime(new DateTimeOffset(utc, TimeSpan.Zero), Brasil);

    public static DateOnly DataBrasil(DateTimeOffset instante) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(instante, Brasil).DateTime);

    public static DateOnly HojeBrasil() => DataBrasil(DateTimeOffset.UtcNow);

    public static DateTime InicioDoDiaUtc(DateOnly dia) =>
        TimeZoneInfo.ConvertTimeToUtc(dia.ToDateTime(TimeOnly.MinValue), Brasil);
}
