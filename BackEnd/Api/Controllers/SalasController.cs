using Api.Common;
using Api.Features.Salas.Atualizar;
using Api.Features.Salas.Criar;
using Api.Features.Salas.Excluir;
using Api.Features.Salas.Listar;
using Api.Features.Salas.Models;
using Api.Features.Salas.ObterPorId;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController, Route("api/salas")]
public class SalasController : ControllerBase
{
    [HttpGet, AllowAnonymous]
    public async Task<IActionResult> Listar(int? blocoId, TipoSala? tipo, [FromServices] ListarSalasHandler handler, CancellationToken cancellationToken) =>
        (await handler.Handle(blocoId, tipo, cancellationToken)).ToActionResult("Salas carregadas.");

    [HttpGet("{id:int}"), AllowAnonymous]
    public async Task<IActionResult> Obter(int id, [FromServices] ObterSalaHandler handler, CancellationToken cancellationToken) =>
        (await handler.Handle(id, cancellationToken)).ToActionResult("Sala carregada.");

    [HttpPost, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Criar(CriarSalaCommand command, [FromServices] CriarSalaHandler handler, CancellationToken cancellationToken) =>
        (await handler.Handle(command, cancellationToken)).ToCreatedResult(id => $"/api/salas/{id}", "Sala criada.");

    [HttpPut("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Atualizar(int id, AtualizarSalaCommand command, [FromServices] AtualizarSalaHandler handler, CancellationToken cancellationToken) =>
        (await handler.Handle(command with { Id = id }, cancellationToken)).ToActionResult("Sala atualizada.");

    [HttpDelete("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Excluir(int id, [FromServices] ExcluirSalaHandler handler, CancellationToken cancellationToken) =>
        (await handler.Handle(id, cancellationToken)).ToActionResult("Sala excluída.");
}
