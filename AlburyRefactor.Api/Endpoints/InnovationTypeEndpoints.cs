using MediatR;

public static class InnovationTypeEndpoints
{
    public static void MapInnovationTypeEndpoints(this WebApplication app)
    {
        app.MapGet("/innovationTypes/{id:guid?}", async (ISender sender, Guid? id) =>
        {
            if (id.HasValue)
            {
                var query = new GetInnovationTypeByIdQuery(id.Value);
                var result = await sender.Send(query);
                return Results.Ok(result);
            }
            else
            {
                var query = new GetAllInnovationTypesQuery();
                var result = await sender.Send(query);
                return Results.Ok(result);
            }
        }).RequireAuthorization();
    }
}