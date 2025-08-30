using Albury.Ideas.Commands;
using MediatR;

public static class IdeaEndpoints
{
    public static void MapIdeaEndpoints(this WebApplication app)
    {
        Guid testUserId = Guid.Parse("1fedc57b-74b7-4173-81fe-355fdb64e64a");

        // Idea CRUD
        app.MapGet("/ideas/{id:guid?}", async (ISender sender, Guid? id) =>
        {
            if (id.HasValue)
            {
                var query = new GetIdeaByIdQuery(id.Value);
                var result = await sender.Send(query);
                return Results.Ok(result);
            }
            else
            {
                var query = new GetIdeasQuery();
                var result = await sender.Send(query);
                return Results.Ok(result);
            }
        }).RequireAuthorization();

        app.MapPost("/ideas", async (ISender sender, CreateIdeaCommand command) =>
        {
            var result = await sender.Send(command);
            return Results.Created($"/ideas/{result.Id}", result);
        }).RequireAuthorization();

        app.MapPut("/ideas/{ideaId:guid}", async (ISender sender, Guid ideaId, UpdateIdeaCommand command) =>
        {
            if (command is null || command.Id != ideaId)
            {
                return Results.BadRequest();
            }

            var result = await sender.Send(command);
            return Results.Ok(result);
        }).RequireAuthorization("AdminGroup");

        app.MapDelete("/ideas/{id:guid}", async (ISender sender, Guid id) =>
        {
            var command = new DeleteIdeaCommand(id);
            var result = await sender.Send(command);
            return result ? Results.NoContent() : Results.NotFound();
        }).RequireAuthorization("AdminGroup");

        // Voting
        app.MapPost("/ideas/{ideaId:guid}/vote", async (ISender sender, Guid ideaId, VoteOnIdeaCommand command) =>
        {
            if (command is null || command.IdeaId != ideaId)
            {
                return Results.BadRequest();
            }

            var result = await sender.Send(command);
            return Results.Created($"/ideas/{ideaId}/vote", result);
        }).RequireAuthorization();

        // Commenting
        app.MapPost("/ideas/{ideaId:guid}/comment", async (ISender sender, Guid ideaId, CommentOnIdeaCommand command) =>
        {
            if (command is null || command.IdeaId != ideaId)
            {
                return Results.BadRequest();
            }

            var result = await sender.Send(command);

            return Results.Created($"/ideas/{ideaId}/comment", result);
        }).RequireAuthorization();

        app.MapDelete("/ideas/{ideaId:guid}/comment/{commentId:guid}", async (ISender sender, Guid ideaId, Guid commentId) =>
        {
            var command = new DeleteCommentOnIdeaCommand(ideaId, commentId);
            var result = await sender.Send(command);
            return result ? Results.NoContent() : Results.NotFound();
        }).RequireAuthorization("AdminGroup");

        // Approvals
        app.MapPost("/ideas/{ideaId:guid}/approval", async (ISender sender, Guid ideaId, ApprovalOfIdeaCommand command) =>
        {
            if (command is null || command.IdeaId != ideaId)
            {
                return Results.BadRequest();
            }
            var result = await sender.Send(command);
            return Results.Created($"/ideas/{ideaId}/approval", result);
        }).RequireAuthorization("AdminGroup");
    }
}