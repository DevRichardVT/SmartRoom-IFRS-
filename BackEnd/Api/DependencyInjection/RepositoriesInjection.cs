using Api.Features.Abstractions;
using Api.Infrastructure.Repositories;

namespace Api.DependencyInjection;

public static class RepositoriesInjection
{
    public static IServiceCollection AddRepositoriesInjection(this IServiceCollection services)
    {
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IBlocoRepository, BlocoRepository>();
        services.AddScoped<ISalaRepository, SalaRepository>();
        services.AddScoped<IReservaRepository, ReservaRepository>();

        return services;
    }
}