using Api.Common;
using Api.Features.Blocos.Atualizar;
using Api.Features.Blocos.Criar;
using Api.Features.Blocos.Excluir;
using Api.Features.Blocos.Listar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Features.Blocos;

[ApiController, Route("api/blocos")]
public class BlocosController : ControllerBase
{
    [HttpGet, AllowAnonymous]
    public async Task<IActionResult> Listar([FromServices] ListarBlocosHandler handler, CancellationToken ct) =>
        (await handler.Handle(ct)).ToActionResult("Blocos carregados.");

    [HttpPost, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Criar(CriarBlocoCommand cmd, [FromServices] CriarBlocoHandler handler, CancellationToken ct) =>
        (await handler.Handle(cmd, ct)).ToCreatedResult(_ => "/api/blocos", "Bloco criado.");

    [HttpPut("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Atualizar(int id, AtualizarBlocoCommand cmd, [FromServices] AtualizarBlocoHandler handler, CancellationToken ct) =>
        (await handler.Handle(cmd with { Id = id }, ct)).ToActionResult("Bloco atualizado.");

    [HttpDelete("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Excluir(int id, [FromServices] ExcluirBlocoHandler handler, CancellationToken ct) =>
        (await handler.Handle(id, ct)).ToActionResult("Bloco excluído.");
}
