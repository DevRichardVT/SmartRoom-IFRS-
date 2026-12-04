using Api.Common;
using CSharpFunctionalExtensions;
using MediatR;

namespace Api.Features.Auth.Login;

public sealed record LoginCommand(string Email, string Senha) : IRequest<Result<LoginResponse, Error>>;
