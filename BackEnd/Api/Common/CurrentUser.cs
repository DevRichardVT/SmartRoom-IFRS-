using Api.Features.Usuarios.Modelos;

namespace Api.Common;

public interface ICurrentUser
{
    int Id { get; }
    Perfil Perfil { get; }
    bool IsAdmin { get; }
}

public sealed class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    System.Security.Claims.ClaimsPrincipal User => accessor.HttpContext!.User;
    public int Id => int.Parse(User.FindFirst("sub")!.Value);
    public Perfil Perfil => Enum.Parse<Perfil>(User.FindFirst("role")!.Value);
    public bool IsAdmin => Perfil == Perfil.Admin;
}
