using MediatR;

public static class StageEndpoints
{
    public static void MapStageEndpoints(this WebApplication app)
    {
        app.MapGet("/stages/{id:guid?}", async (ISender sender, Guid? id) =>
        {
            if (id.HasValue)
            {
                var query = new GetStageByIdQuery(id.Value);
                var result = await sender.Send(query);
                return Results.Ok(result);
            }
            else
            {
                var query = new GetAllStagesQuery();
                var result = await sender.Send(query);
                return Results.Ok(result);
            }
        }).RequireAuthorization();
    }
}