using AlburyRefactor.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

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