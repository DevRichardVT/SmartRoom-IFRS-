using Api.Common;
using Api.Features.Auth.Login;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Features.Auth;

[ApiController, Route("api/auth")]
public class AuthController : ControllerBase
{
    [HttpPost("login"), AllowAnonymous]
    public async Task<IActionResult> Login(LoginCommand cmd, [FromServices] LoginHandler handler, CancellationToken ct) =>
        (await handler.Handle(cmd, ct)).ToActionResult("Login realizado.");
}
