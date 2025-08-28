using Albury.Ideas;
using MediatR;

/// <summary>
/// Command for casting a comment on an idea.
/// </summary>
/// <param name="IdeaId">The ID of the idea being deleted.</param>
/// <param name="CommentId">The ID of the comment being deleted.</param>
public record DeleteCommentOnIdeaCommand(Guid IdeaId, Guid CommentId ) : IRequest<bool>;