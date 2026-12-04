using Api.Features.Blocos.Queries;
using Api.Features.Reservas.Queries;
using Api.Features.Salas.Queries;
using Api.Features.Usuarios.Queries;

namespace Api.DependencyInjection;

public static class QueriesInjection
{
    public static IServiceCollection AddQueriesInjection(this IServiceCollection services)
    {
        services.AddScoped<IBlocosQueries, BlocosQueries>();
        services.AddScoped<ISalasQueries, SalasQueries>();
        services.AddScoped<IReservasQueries, ReservasQueries>();
        services.AddScoped<IUsuariosQueries, UsuariosQueries>();

        return services;
    }
}
