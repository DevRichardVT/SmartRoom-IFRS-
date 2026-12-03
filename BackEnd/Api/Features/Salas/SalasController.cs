using Api.Common;
using Api.Features.Salas.Atualizar;
using Api.Features.Salas.Criar;
using Api.Features.Salas.Excluir;
using Api.Features.Salas.Listar;
using Api.Features.Salas.ObterPorId;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Features.Salas;

[ApiController, Route("api/salas")]
public class SalasController : ControllerBase
{
    [HttpGet, AllowAnonymous]
    public async Task<IActionResult> Listar(int? blocoId, TipoSala? tipo, [FromServices] ListarSalasHandler handler, CancellationToken ct) =>
        (await handler.Handle(blocoId, tipo, ct)).ToActionResult("Salas carregadas.");

    [HttpGet("{id:int}"), AllowAnonymous]
    public async Task<IActionResult> Obter(int id, [FromServices] ObterSalaHandler handler, CancellationToken ct) =>
        (await handler.Handle(id, ct)).ToActionResult("Sala carregada.");

    [HttpPost, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Criar(CriarSalaCommand cmd, [FromServices] CriarSalaHandler handler, CancellationToken ct) =>
        (await handler.Handle(cmd, ct)).ToCreatedResult(id => $"/api/salas/{id}", "Sala criada.");

    [HttpPut("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Atualizar(int id, AtualizarSalaCommand cmd, [FromServices] AtualizarSalaHandler handler, CancellationToken ct) =>
        (await handler.Handle(cmd with { Id = id }, ct)).ToActionResult("Sala atualizada.");

    [HttpDelete("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Excluir(int id, [FromServices] ExcluirSalaHandler handler, CancellationToken ct) =>
        (await handler.Handle(id, ct)).ToActionResult("Sala excluída.");
}
