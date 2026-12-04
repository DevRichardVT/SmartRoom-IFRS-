using Api.Common;
using Api.Features.Usuarios.Modelos;
using CSharpFunctionalExtensions;
using MediatR;

namespace Api.Features.Usuarios.Criar;

public sealed record CriarUsuarioCommand(string Nome, string Email, string Senha, Perfil Perfil) : IRequest<Result<int, Error>>;
