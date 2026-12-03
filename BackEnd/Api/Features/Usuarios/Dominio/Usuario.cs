using Api.Features.Usuarios.Modelos;

namespace Api.Features.Usuarios.Dominio;

public sealed class Usuario
{
    public int Id { get; init; }
    public string Nome { get; init; } = "";
    public string Email { get; init; } = "";
    public string SenhaHash { get; init; } = "";
    public Perfil Perfil { get; init; }
    public bool Ativo { get; init; }
    public DateTime CriadoEm { get; init; }
}
