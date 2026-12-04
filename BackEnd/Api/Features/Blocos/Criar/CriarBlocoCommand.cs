using Api.Common;
using CSharpFunctionalExtensions;
using MediatR;

namespace Api.Features.Blocos.Criar;

public sealed record CriarBlocoCommand(string Nome) : IRequest<Result<int, Error>>;
