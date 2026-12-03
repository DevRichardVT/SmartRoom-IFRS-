using Api.Common;
using Api.Features.Reservas.Atualizar;
using Api.Features.Reservas.Cancelar;
using Api.Features.Reservas.Criar;
using Api.Features.Reservas.Listar;
using Api.Features.Reservas.Minhas;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController, Route("api/reservas")]
public class ReservasController : ControllerBase
{
    [HttpGet, AllowAnonymous]
    public async Task<IActionResult> Listar(int? salaId, DateOnly? de, DateOnly? ate, [FromServices] ListarReservasHandler handler, CancellationToken cancellationToken) =>
        (await handler.Handle(salaId, de, ate, cancellationToken)).ToActionResult("Reservas carregadas.");

    [HttpGet("minhas"), Authorize]
    public async Task<IActionResult> Minhas([FromServices] MinhasReservasHandler handler, CancellationToken cancellationToken) =>
        (await handler.Handle(cancellationToken)).ToActionResult("Reservas carregadas.");

    [HttpPost, Authorize(Roles = "Admin,Professor")]
    public async Task<IActionResult> Criar(CriarReservaCommand command, [FromServices] CriarReservaHandler handler, CancellationToken cancellationToken) =>
        (await handler.Handle(command, cancellationToken)).ToCreatedResult(_ => "/api/reservas/minhas", "Reserva criada.");

    [HttpPut("{id:int}"), Authorize]
    public async Task<IActionResult> Atualizar(int id, AtualizarReservaCommand command, [FromServices] AtualizarReservaHandler handler, CancellationToken cancellationToken) =>
        (await handler.Handle(command with { Id = id }, cancellationToken)).ToActionResult("Reserva atualizada.");

    [HttpDelete("{id:int}"), Authorize]
    public async Task<IActionResult> Cancelar(int id, [FromServices] CancelarReservaHandler handler, CancellationToken cancellationToken) =>
        (await handler.Handle(id, cancellationToken)).ToActionResult("Reserva cancelada.");
}
