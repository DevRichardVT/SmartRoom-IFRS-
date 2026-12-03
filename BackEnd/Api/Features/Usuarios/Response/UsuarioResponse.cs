using Api.Features.Usuarios.Modelos;

namespace Api.Features.Usuarios.Response;

public sealed record UsuarioResponse(int Id, string Nome, string Email, Perfil Perfil, bool Ativo);
