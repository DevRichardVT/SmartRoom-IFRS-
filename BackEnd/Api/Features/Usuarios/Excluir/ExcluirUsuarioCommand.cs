using Api.Common;
using CSharpFunctionalExtensions;
using MediatR;

namespace Api.Features.Usuarios.Excluir;

public sealed record ExcluirUsuarioCommand(int Id) : IRequest<UnitResult<Error>>;
