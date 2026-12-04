using Api.Common;
using Api.Features.Reservas.Validations;
using CSharpFunctionalExtensions;
using MediatR;

namespace Api.Features.Reservas.Criar;

public sealed record CriarReservaCommand(int SalaId, DateTimeOffset Inicio, DateTimeOffset Fim, string Finalidade) : IHorarioReserva, IRequest<Result<int, Error>>;
