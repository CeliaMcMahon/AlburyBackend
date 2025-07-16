using MediatR;

public static class ImpactEndpoints
{
    public static void MapImpactEndpoints(this WebApplication app)
    {
        app.MapGet("/impacts/{id:guid?}", async (ISender sender, Guid? id) =>
        {
            if (id.HasValue)
            {
                var query = new GetImpactByIdQuery(id.Value);
                var result = await sender.Send(query);
                return Results.Ok(result);
            }
            else
            {
                var query = new GetAllImpactsQuery();
                var result = await sender.Send(query);
                return Results.Ok(result);
            }
        }).RequireAuthorization();
    }
}