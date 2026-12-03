using Api.Features.Usuarios.Dominio;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Api.Core.Config;

public interface ITokenService
{
    (string Token, DateTimeOffset ExpiraEm) Gerar(Usuario u);
}

public sealed class JwtTokenService(IConfiguration cfg) : ITokenService
{
    public (string Token, DateTimeOffset ExpiraEm) Gerar(Usuario u)
    {
        var expira = DateTimeOffset.UtcNow.AddHours(8);
        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = cfg["Jwt:Issuer"],
            Audience = cfg["Jwt:Audience"],
            Expires = expira.UtcDateTime,
            Claims = new Dictionary<string, object>
            {
                ["sub"] = u.Id.ToString(), ["name"] = u.Nome, ["email"] = u.Email, ["role"] = u.Perfil.ToString()
            },
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(cfg["Jwt:Key"]!)), SecurityAlgorithms.HmacSha256)
        });
        return (token, expira);
    }
}