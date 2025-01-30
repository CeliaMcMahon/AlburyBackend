using Albury.Ideas;
using AlburyRefactor.Api.Options;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Options;

public static class DependencyInjection
{
    public static IServiceCollection AddApi(this IServiceCollection services)
    {

        services.AddSingleton(provider =>
        {
            var options = provider.GetRequiredService<IOptions<CosmosOptions>>();
            return new CosmosClient(options.Value.Endpoint, options.Value.PrimaryKey);
        });

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblies(typeof(DependencyInjection).Assembly);
        });

        services.AddScoped<IIdeaRepository, CosmosIdeaRepository>();
        services.AddScoped<IClusterRepository, CosmosClusterRepository>();
        services.AddScoped<IToward2050Repository, CosmosToward2050Repository>();
        services.AddScoped<ISuccessPillarRepository, CosmosSuccessPillarRepository>();
        services.AddScoped<IInnovationTypeRepository, CosmosInnovationTypeRepository>();
        services.AddScoped<IStageRepository, CosmosStageRepository>();
        services.AddScoped<IImpactRepository, CosmosImpactRepository>();
        // services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}