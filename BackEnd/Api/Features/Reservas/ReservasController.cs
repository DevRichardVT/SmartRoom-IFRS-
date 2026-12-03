using Api.Common;
using Api.Features.Reservas.Atualizar;
using Api.Features.Reservas.Cancelar;
using Api.Features.Reservas.Criar;
using Api.Features.Reservas.Listar;
using Api.Features.Reservas.Minhas;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Features.Reservas;

[ApiController, Route("api/reservas")]
public class ReservasController : ControllerBase
{
    [HttpGet, AllowAnonymous]
    public async Task<IActionResult> Listar(int? salaId, DateOnly? de, DateOnly? ate, [FromServices] ListarReservasHandler handler, CancellationToken ct) =>
        (await handler.Handle(salaId, de, ate, ct)).ToActionResult("Reservas carregadas.");

    [HttpGet("minhas"), Authorize]
    public async Task<IActionResult> Minhas([FromServices] MinhasReservasHandler handler, CancellationToken ct) =>
        (await handler.Handle(ct)).ToActionResult("Reservas carregadas.");

    [HttpPost, Authorize(Roles = "Admin,Professor")]
    public async Task<IActionResult> Criar(CriarReservaCommand cmd, [FromServices] CriarReservaHandler handler, CancellationToken ct) =>
        (await handler.Handle(cmd, ct)).ToCreatedResult(_ => "/api/reservas/minhas", "Reserva criada.");

    [HttpPut("{id:int}"), Authorize]
    public async Task<IActionResult> Atualizar(int id, AtualizarReservaCommand cmd, [FromServices] AtualizarReservaHandler handler, CancellationToken ct) =>
        (await handler.Handle(cmd with { Id = id }, ct)).ToActionResult("Reserva atualizada.");

    [HttpDelete("{id:int}"), Authorize]
    public async Task<IActionResult> Cancelar(int id, [FromServices] CancelarReservaHandler handler, CancellationToken ct) =>
        (await handler.Handle(id, ct)).ToActionResult("Reserva cancelada.");
}
