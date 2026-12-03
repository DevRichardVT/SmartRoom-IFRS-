using Api.Features.Usuarios;

namespace Api.Features.Auth.Login;

public record LoginResponse(string Token, string Nome, Perfil Perfil, DateTimeOffset ExpiraEm);
