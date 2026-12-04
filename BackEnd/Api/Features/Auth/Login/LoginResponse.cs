using Api.Features.Usuarios.Modelos;

namespace Api.Features.Auth.Login;

public record LoginResponse(string Token, string Nome, Perfil Perfil, DateTimeOffset ExpiraEm);
