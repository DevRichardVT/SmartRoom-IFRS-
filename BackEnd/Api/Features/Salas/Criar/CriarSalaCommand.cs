using Api.Features.Salas.Models;

namespace Api.Features.Salas.Criar;

public sealed record CriarSalaCommand(int BlocoId, string Nome, TipoSala Tipo, int Capacidade);
