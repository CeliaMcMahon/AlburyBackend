using MediatR;

public static class Toward2050Endpoints
{
    public static void MapToward2050Endpoints(this WebApplication app)
    {
        app.MapGet("/toward2050s/{id:guid?}", async (ISender sender, Guid? id) =>
        {
            if (id.HasValue)
            {
                var query = new GetToward2050ByIdQuery(id.Value);
                var result = await sender.Send(query);
                return Results.Ok(result);
            }
            else
            {
                var query = new GetAllToward2050sQuery();
                var result = await sender.Send(query);
                return Results.Ok(result);
            }
        }).RequireAuthorization();
    }
}