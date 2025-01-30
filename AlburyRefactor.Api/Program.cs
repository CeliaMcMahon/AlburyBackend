using AlburyRefactor.Api.Endpoints;
using AlburyRefactor.Api.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<CosmosOptions>(builder.Configuration.GetSection("Cosmos"));

builder.Services.AddApi();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapClusterEndpoints();
app.MapIdeaEndpoints();
app.MapImpactEndpoints();
app.MapInnovationTypeEndpoints();
app.MapStageEndpoints();
app.MapSuccessPillarEndpoints();
app.MapToward2050Endpoints();

app.Run();