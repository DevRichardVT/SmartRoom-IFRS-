namespace Api.Features.Usuarios;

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
