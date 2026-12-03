using Api.Features.Blocos.Queries;

namespace Api.DependencyInjection;

public static class QueriesInjection
{
    public static IServiceCollection AddQueriesInjection(this IServiceCollection services)
    {
        services.AddTransient<IBlocosQueries, BlocosQueries>();

        return services;
    }
}