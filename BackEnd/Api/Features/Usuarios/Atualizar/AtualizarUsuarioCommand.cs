using Api.Common;
using Api.Features.Usuarios.Modelos;
using CSharpFunctionalExtensions;
using MediatR;

namespace Api.Features.Usuarios.Atualizar;

public sealed record AtualizarUsuarioCommand(int Id, string Nome, string Email, Perfil Perfil, bool Ativo, string? NovaSenha) : IRequest<UnitResult<Error>>;
