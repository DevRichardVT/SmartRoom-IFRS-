using Api.Features.Salas.Models;

namespace Api.Features.Salas.Response;

public sealed record SalaResponse(int Id, int BlocoId, string Bloco, string Nome, TipoSala Tipo, int Capacidade, bool Ativa);
