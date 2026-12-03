using Api.Common;
using Api.Features.Usuarios.Atualizar;
using Api.Features.Usuarios.Criar;
using Api.Features.Usuarios.Excluir;
using Api.Features.Usuarios.Listar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController, Route("api/usuarios"), Authorize(Roles = "Admin")]
public class UsuariosController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar([FromServices] ListarUsuariosHandler handler, CancellationToken cancellationToken) =>
        (await handler.Handle(cancellationToken)).ToActionResult("Usuários carregados.");

    [HttpPost]
    public async Task<IActionResult> Criar(CriarUsuarioCommand command, [FromServices] CriarUsuarioHandler handler, CancellationToken cancellationToken) =>
        (await handler.Handle(command, cancellationToken)).ToCreatedResult(_ => "/api/usuarios", "Usuário criado.");

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, AtualizarUsuarioCommand command, [FromServices] AtualizarUsuarioHandler handler, CancellationToken cancellationToken) =>
        (await handler.Handle(command with { Id = id }, cancellationToken)).ToActionResult("Usuário atualizado.");

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id, [FromServices] ExcluirUsuarioHandler handler, CancellationToken cancellationToken) =>
        (await handler.Handle(id, cancellationToken)).ToActionResult("Usuário excluído.");
}
