using MediatR;

namespace AlburyRefactor.Api.Endpoints;

public static class ClusterEndpoints
{
    public static void MapClusterEndpoints(this WebApplication app)
    {
        app.MapGet("/clusters/{id:guid?}", async (ISender sender, Guid? id) =>
        {
            if (id.HasValue)
            {
                var query = new GetClusterByIdQuery(id.Value);
                var result = await sender.Send(query);
                return Results.Ok(result);
            }
            else
            {
                var query = new GetAllClustersQuery();
                var result = await sender.Send(query);
                return Results.Ok(result);
            }
        }).RequireAuthorization();
    }
}