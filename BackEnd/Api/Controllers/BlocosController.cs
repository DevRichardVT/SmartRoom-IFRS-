using Api.Common;
using Api.Features.Blocos.Atualizar;
using Api.Features.Blocos.Criar;
using Api.Features.Blocos.Excluir;
using Api.Features.Blocos.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController, Route("api/blocos")]
public class BlocosController(IMediator mediator, IBlocosQueries blocosQueries) : ControllerBase
{
    [HttpGet, AllowAnonymous]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
        => Ok(await blocosQueries.ListarAsync(cancellationToken));

    [HttpPost, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Criar(CriarBlocoCommand command, [FromServices] CriarBlocoHandler handler, CancellationToken cancellationToken) =>
        (await handler.Handle(command, cancellationToken)).ToCreatedResult(_ => "/api/blocos", "Bloco criado.");

    [HttpPut("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Atualizar(int id, AtualizarBlocoCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command with { Id = id }, cancellationToken);

        if (result.IsFailure)
            return NotFound(result);

        return Ok();
    }

    [HttpDelete("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Excluir(int id, [FromServices] ExcluirBlocoHandler handler, CancellationToken cancellationToken) =>
        (await handler.Handle(id, cancellationToken)).ToActionResult("Bloco excluído.");
}