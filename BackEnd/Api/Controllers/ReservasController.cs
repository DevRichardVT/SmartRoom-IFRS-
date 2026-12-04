using Api.Common;
using Api.Features.Reservas.Atualizar;
using Api.Features.Reservas.Cancelar;
using Api.Features.Reservas.Criar;
using Api.Features.Reservas.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController, Route("api/reservas")]
public class ReservasController(IMediator mediator, IReservasQueries reservasQueries, ICurrentUser usuario) : ApiControllerBase
{
    [HttpGet, AllowAnonymous]
    public async Task<IActionResult> Listar(int? salaId, DateOnly? de, DateOnly? ate, CancellationToken cancellationToken)
    {
        var result = await reservasQueries.ListarAsync(salaId, de, ate, cancellationToken);
        if (result.IsFailure)
            return Problem(result.Error);

        return Ok(result.Value);
    }

    [HttpGet("minhas"), Authorize]
    public async Task<IActionResult> Minhas(CancellationToken cancellationToken)
        => Ok(await reservasQueries.ListarDoUsuarioAsync(usuario.Id, cancellationToken));

    [HttpPost, Authorize(Roles = "Admin,Professor")]
    public async Task<IActionResult> Criar(CriarReservaCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        if (result.IsFailure)
            return Problem(result.Error);

        return Created("/api/reservas/minhas", new { id = result.Value });
    }

    [HttpPut("{id:int}"), Authorize]
    public async Task<IActionResult> Atualizar(int id, AtualizarReservaCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command with { Id = id }, cancellationToken);
        if (result.IsFailure)
            return Problem(result.Error);

        return NoContent();
    }

    [HttpDelete("{id:int}"), Authorize]
    public async Task<IActionResult> Cancelar(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CancelarReservaCommand(id), cancellationToken);
        if (result.IsFailure)
            return Problem(result.Error);

        return NoContent();
    }
}
