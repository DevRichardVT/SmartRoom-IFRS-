namespace Api.Features.Reservas.Response;

public sealed record ReservaResponse(int Id, int SalaId, string Sala, string Bloco, int UsuarioId, string Professor,
    DateTimeOffset Inicio, DateTimeOffset Fim, string Finalidade);
