using CSharpFunctionalExtensions;
using MediatR;

namespace Api.Features.Blocos.Auth.Login;

public record LoginCommand(string Email, string Senha) : IRequest<Result<LoginResponse>>;
