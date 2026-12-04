using Api.Common;
using CSharpFunctionalExtensions;
using MediatR;

namespace Api.Features.Blocos.Atualizar;

public sealed record AtualizarBlocoCommand(int Id, string Nome) : IRequest<UnitResult<Error>>;
