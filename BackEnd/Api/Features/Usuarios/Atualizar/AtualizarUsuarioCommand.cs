using Api.Features.Usuarios.Modelos;

namespace Api.Features.Usuarios.Atualizar;

public sealed record AtualizarUsuarioCommand(int Id, string Nome, string Email, Perfil Perfil, bool Ativo, string? NovaSenha);
