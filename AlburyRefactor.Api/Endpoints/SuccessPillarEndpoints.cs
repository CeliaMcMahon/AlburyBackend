using MediatR;

public static class SuccessPillarEndpoints
{
    public static void MapSuccessPillarEndpoints(this WebApplication app)
    {
        app.MapGet("/successPillars/{id:guid?}", async (ISender sender, Guid? id) =>
        {
            if (id.HasValue)
            {
                var query = new GetSuccessPillarByIdQuery(id.Value);
                var result = await sender.Send(query);
                return Results.Ok(result);
            }
            else
            {
                var query = new GetAllSuccessPillarsQuery();
                var result = await sender.Send(query);
                return Results.Ok(result);
            }
        }).RequireAuthorization();
    }
}