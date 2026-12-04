using Api.Common;
using CSharpFunctionalExtensions;
using MediatR;

namespace Api.Features.Reservas.Cancelar;

public sealed record CancelarReservaCommand(int Id) : IRequest<UnitResult<Error>>;
