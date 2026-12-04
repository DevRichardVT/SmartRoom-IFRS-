using Api.Common;
using Api.Features.Salas.Models;
using CSharpFunctionalExtensions;
using MediatR;

namespace Api.Features.Salas.Criar;

public sealed record CriarSalaCommand(int BlocoId, string Nome, TipoSala Tipo, int Capacidade) : IRequest<Result<int, Error>>;
