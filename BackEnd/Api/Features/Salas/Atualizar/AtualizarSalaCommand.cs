using Api.Features.Salas.Models;

namespace Api.Features.Salas.Atualizar;

public sealed record AtualizarSalaCommand(int Id, int BlocoId, string Nome, TipoSala Tipo, int Capacidade, bool Ativa);
