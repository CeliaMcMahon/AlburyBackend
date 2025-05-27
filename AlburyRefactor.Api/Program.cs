using AlburyRefactor.Api.Endpoints;
using AlburyRefactor.Api.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<CosmosOptions>(builder.Configuration.GetSection("Cosmos"));

builder.Services.AddApi();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(
        policy =>
        {
            policy.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod();
        });
});

var app = builder.Build();

app.UseHttpsRedirection();
app.UseCors();

app.MapClusterEndpoints();
app.MapIdeaEndpoints();
app.MapImpactEndpoints();
app.MapInnovationTypeEndpoints();
app.MapStageEndpoints();
app.MapSuccessPillarEndpoints();
app.MapToward2050Endpoints();


app.Run();