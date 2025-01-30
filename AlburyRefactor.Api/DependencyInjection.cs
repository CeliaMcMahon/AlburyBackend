using Albury.Ideas;
using Microsoft.Azure.Cosmos;

public static class DependencyInjection
{
    public static IServiceCollection AddApi(this IServiceCollection services)
    {

        var cosmosClient = new CosmosClient("https://albury-db.documents.azure.com:443/", "f5e7jFj5ZRbfNvJ9dGAyS47vVfjRu1t3ozYaoQRgJti1KCGogzjfm2LuZehUaqucSWO9eXrivBEvACDbaXefsw==");

        services.AddSingleton(cosmosClient);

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