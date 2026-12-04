using Api.Common;
using Api.Features.Reservas.Validations;
using CSharpFunctionalExtensions;
using MediatR;

namespace Api.Features.Reservas.Atualizar;

public sealed record AtualizarReservaCommand(int Id, int SalaId, DateTimeOffset Inicio, DateTimeOffset Fim, string Finalidade) : IHorarioReserva, IRequest<UnitResult<Error>>;
