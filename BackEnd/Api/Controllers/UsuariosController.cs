using Api.Features.Usuarios.Atualizar;
using Api.Features.Usuarios.Criar;
using Api.Features.Usuarios.Excluir;
using Api.Features.Usuarios.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController, Route("api/usuarios"), Authorize(Roles = "Admin")]
public class UsuariosController(IMediator mediator, IUsuariosQueries usuariosQueries) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
        => Ok(await usuariosQueries.ListarAsync(cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Criar(CriarUsuarioCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        if (result.IsFailure)
            return Problem(result.Error);

        return Created("/api/usuarios", new { id = result.Value });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, AtualizarUsuarioCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command with { Id = id }, cancellationToken);
        if (result.IsFailure)
            return Problem(result.Error);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ExcluirUsuarioCommand(id), cancellationToken);
        if (result.IsFailure)
            return Problem(result.Error);

        return NoContent();
    }
}
