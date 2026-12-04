using Api.Features.Blocos.Atualizar;
using Api.Features.Blocos.Criar;
using Api.Features.Blocos.Excluir;
using Api.Features.Blocos.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController, Route("api/blocos")]
public class BlocosController(IMediator mediator, IBlocosQueries blocosQueries) : ApiControllerBase
{
    [HttpGet, AllowAnonymous]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
        => Ok(await blocosQueries.ListarAsync(cancellationToken));

    [HttpPost, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Criar(CriarBlocoCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        if (result.IsFailure)
            return Problem(result.Error);

        return Created("/api/blocos", new { id = result.Value });
    }

    [HttpPut("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Atualizar(int id, AtualizarBlocoCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command with { Id = id }, cancellationToken);
        if (result.IsFailure)
            return Problem(result.Error);

        return NoContent();
    }

    [HttpDelete("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Excluir(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ExcluirBlocoCommand(id), cancellationToken);
        if (result.IsFailure)
            return Problem(result.Error);

        return NoContent();
    }
}
