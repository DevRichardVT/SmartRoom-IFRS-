using Api.Common;
using CSharpFunctionalExtensions;
using MediatR;

namespace Api.Features.Blocos.Excluir;

public sealed record ExcluirBlocoCommand(int Id) : IRequest<UnitResult<Error>>;
