using AlburyRefactor.Api.Endpoints;
using AlburyRefactor.Api.Options;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

var authOptions = builder.Configuration.GetSection("Auth").Get<AuthOptions>()
    ?? throw new InvalidOperationException("Auth options have not been specified in the configuration.");

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.Authority = authOptions.Endpoint;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = authOptions.Endpoint,
            ValidateAudience = false
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminGroup", policy =>
    {
        policy.RequireAssertion(context =>
        {
            var groupClaims = context.User.FindAll("groups").Select(c => c.Value);
            return groupClaims.Contains(authOptions.AdminGroupId);
        });
    });
});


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

app.UseAuthentication();
app.UseAuthorization();

app.MapClusterEndpoints();
app.MapIdeaEndpoints();
app.MapImpactEndpoints();
app.MapInnovationTypeEndpoints();
app.MapStageEndpoints();
app.MapSuccessPillarEndpoints();
app.MapToward2050Endpoints();

app.Run();