namespace Api.Features.Usuarios.Criar;

public sealed record CriarUsuarioCommand(string Nome, string Email, string Senha, Perfil Perfil);
