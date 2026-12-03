using Api.Common;
using Api.Features.Usuarios.Atualizar;
using Api.Features.Usuarios.Criar;
using Api.Features.Usuarios.Excluir;
using Api.Features.Usuarios.Listar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Features.Usuarios;

[ApiController, Route("api/usuarios"), Authorize(Roles = "Admin")]
public class UsuariosController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar([FromServices] ListarUsuariosHandler handler, CancellationToken ct) =>
        (await handler.Handle(ct)).ToActionResult("Usuários carregados.");

    [HttpPost]
    public async Task<IActionResult> Criar(CriarUsuarioCommand cmd, [FromServices] CriarUsuarioHandler handler, CancellationToken ct) =>
        (await handler.Handle(cmd, ct)).ToCreatedResult(_ => "/api/usuarios", "Usuário criado.");

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, AtualizarUsuarioCommand cmd, [FromServices] AtualizarUsuarioHandler handler, CancellationToken ct) =>
        (await handler.Handle(cmd with { Id = id }, ct)).ToActionResult("Usuário atualizado.");

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id, [FromServices] ExcluirUsuarioHandler handler, CancellationToken ct) =>
        (await handler.Handle(id, ct)).ToActionResult("Usuário excluído.");
}
