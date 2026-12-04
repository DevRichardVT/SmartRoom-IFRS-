using Api.Common;
using Api.Features.Salas.Models;
using CSharpFunctionalExtensions;
using MediatR;

namespace Api.Features.Salas.Atualizar;

public sealed record AtualizarSalaCommand(int Id, int BlocoId, string Nome, TipoSala Tipo, int Capacidade, bool Ativa) : IRequest<UnitResult<Error>>;
