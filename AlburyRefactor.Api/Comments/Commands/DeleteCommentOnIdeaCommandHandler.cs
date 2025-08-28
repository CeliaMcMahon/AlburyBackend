using Albury.Ideas;
using MediatR;

namespace Albury.Comments.Handlers;

/// <summary>
/// Handles the operation of deleting a comment from an existing idea.
/// This class implements IRequestHandler to process DeleteCommentOnIdeaCommand requests,
/// integrating with MediatR for command-query separation.
/// </summary>
public class DeleteCommentOnIdeaCommandHandler : IRequestHandler<DeleteCommentOnIdeaCommand, bool>
{
    /// <summary>
    /// Repository for managing Idea entities in the data store.
    /// </summary>
    private readonly IIdeaRepository _repository;

    /// <summary>
    /// Initializes a new instance of the DeleteCommentOnIdeaCommandHandler class.
    /// </summary>
    /// <param name="repository">The IIdeaRepository used for data access operations.</param>
    public DeleteCommentOnIdeaCommandHandler(IIdeaRepository repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// Handles the DeleteCommentOnIdeaCommand by retrieving the existing Idea entity,
    /// removing the specified comment, and persisting the changes to the data store.
    /// </summary>
    /// <param name="request">The DeleteCommentOnIdeaCommand containing the IdeaId and CommentId to be deleted.</param>
    /// <param name="cancellationToken">A CancellationToken that can be used to cancel the operation if necessary.</param>
    /// <returns>
    /// A Task representing the asynchronous operation, containing an IdeaResponse
    /// which represents the updated Idea without the deleted comment.
    /// </returns>
    /// <exception cref="NotFoundException">
    /// Thrown when the idea or the comment with the specified Ids is not found in the repository.
    /// </exception>
    /// <exception cref="CommentUpdateException">
    /// Thrown when an error occurs during the comment deletion process.
    /// The inner exception contains more details about the specific error.
    /// </exception>
    public async Task<bool> Handle(DeleteCommentOnIdeaCommand request, CancellationToken cancellationToken)
    {
        Idea idea;

        // Retrieve the existing idea from the repository
        try
        {
            idea = await _repository.GetByIdAsync(request.IdeaId);
            if (idea == null)
            {
                throw new NotFoundException($"Idea with id {request.IdeaId} not found.");
            }
        }
        catch (NotFoundException)
        {
            throw; // Re-throw to preserve the specific exception type
        }
        catch (Exception)
        {
            // Let the middleware handle unexpected errors (e.g., DB connection issues)
            throw;
        }

        // Attempt to remove the specified comment from the idea
        try
        {
            var comment = idea.Comments.FirstOrDefault(c => c.Id == request.CommentId);
            if (comment == null)
            {
                throw new NotFoundException($"Comment with id {request.CommentId} not found on idea {request.IdeaId}.");
            }

            idea.Comments.Remove(comment);

            // Persist the updated idea to the data store
            var updatedIdea = await _repository.UpdateAsync(idea);

            // Convert the updated idea to a response object
            return true;
        }
        catch (NotFoundException)
        {
            throw; // Re-throw specific not found exceptions
        }
        catch (Exception ex)
        {
            // Wrap unexpected errors in a CommentUpdateException for consistent error handling
            throw new CommentUpdateException("An error occurred while deleting the comment.", ex);
        }
    }
}
