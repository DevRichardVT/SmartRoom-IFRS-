namespace Api.Features.Salas;

public sealed record SalaResponse(int Id, int BlocoId, string Bloco, string Nome, TipoSala Tipo, int Capacidade, bool Ativa);
