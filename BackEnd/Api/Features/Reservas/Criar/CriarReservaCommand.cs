using Api.Features.Reservas.Validations;

namespace Api.Features.Reservas.Criar;

public sealed record CriarReservaCommand(int SalaId, DateTimeOffset Inicio, DateTimeOffset Fim, string Finalidade) : IHorarioReserva;
