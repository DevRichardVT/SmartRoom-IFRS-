using Api.Features.Abstractions;
using Api.Features.Usuarios.Dominio;
using Api.Features.Usuarios.Modelos;

namespace Api.Core.Config;

public sealed class AdminSeeder(IServiceProvider sp, IConfiguration cfg) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = sp.CreateAsyncScope();
        var repo = scope.ServiceProvider.GetRequiredService<IUsuarioRepository>();
        if (await repo.ExisteAdminAsync(cancellationToken)) return;

        var email = cfg["Admin:Email"];
        var senha = cfg["Admin:Senha"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
            throw new InvalidOperationException("Nenhum Admin no banco: configure Admin:Email e Admin:Senha nos user-secrets.");

        await repo.InserirAsync(new Usuario
        {
            Nome = "Administrador",
            Email = email.Trim().ToLowerInvariant(),
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(senha),
            Perfil = Perfil.Admin,
            Ativo = true
        }, cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
