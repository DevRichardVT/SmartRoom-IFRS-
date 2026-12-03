namespace Api.Features.Usuarios;

public sealed record UsuarioResponse(int Id, string Nome, string Email, Perfil Perfil, bool Ativo);
