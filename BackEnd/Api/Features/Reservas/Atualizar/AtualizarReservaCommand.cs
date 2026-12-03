using Api.Features.Reservas.Validations;

namespace Api.Features.Reservas.Atualizar;

public sealed record AtualizarReservaCommand(int Id, int SalaId, DateTimeOffset Inicio, DateTimeOffset Fim, string Finalidade) : IHorarioReserva;
