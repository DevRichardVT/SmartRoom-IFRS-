using Api.Common;

namespace Api.Features.Reservas.Response;

// Linha do banco (UTC); a resposta sai no horário de Brasília.
public sealed record ReservaRow(int Id, int SalaId, string Sala, string Bloco, int UsuarioId, string Professor,
    DateTime Inicio, DateTime Fim, string Finalidade)
{
    public ReservaResponse ToResponse() => new(Id, SalaId, Sala, Bloco, UsuarioId, Professor,
        Horario.ParaBrasil(Inicio), Horario.ParaBrasil(Fim), Finalidade);
}
