using Api.Common;
using CSharpFunctionalExtensions;
using MediatR;

namespace Api.Features.Salas.Excluir;

public sealed record ExcluirSalaCommand(int Id) : IRequest<UnitResult<Error>>;
