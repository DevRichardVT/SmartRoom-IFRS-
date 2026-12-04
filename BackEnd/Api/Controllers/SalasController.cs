using Api.Common;
using Api.Features.Salas.Atualizar;
using Api.Features.Salas.Criar;
using Api.Features.Salas.Excluir;
using Api.Features.Salas.Models;
using Api.Features.Salas.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController, Route("api/salas")]
public class SalasController(IMediator mediator, ISalasQueries salasQueries) : ApiControllerBase
{
    [HttpGet, AllowAnonymous]
    public async Task<IActionResult> Listar(int? blocoId, TipoSala? tipo, CancellationToken cancellationToken)
        => Ok(await salasQueries.ListarAsync(blocoId, tipo, cancellationToken));

    [HttpGet("{id:int}"), AllowAnonymous]
    public async Task<IActionResult> Obter(int id, CancellationToken cancellationToken)
    {
        var sala = await salasQueries.ObterPorIdAsync(id, cancellationToken);
        if (sala is null)
            return Problem(Error.NotFound("Sala não encontrada."));

        return Ok(sala);
    }

    [HttpPost, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Criar(CriarSalaCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        if (result.IsFailure)
            return Problem(result.Error);

        return Created($"/api/salas/{result.Value}", new { id = result.Value });
    }

    [HttpPut("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Atualizar(int id, AtualizarSalaCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command with { Id = id }, cancellationToken);
        if (result.IsFailure)
            return Problem(result.Error);

        return NoContent();
    }

    [HttpDelete("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Excluir(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ExcluirSalaCommand(id), cancellationToken);
        if (result.IsFailure)
            return Problem(result.Error);

        return NoContent();
    }
}
