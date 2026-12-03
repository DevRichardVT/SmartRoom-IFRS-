using Api.Features.Usuarios.Modelos;

namespace Api.Features.Blocos.Auth.Login;

public record LoginResponse(string Token, string Nome, Perfil Perfil, DateTimeOffset ExpiraEm);
