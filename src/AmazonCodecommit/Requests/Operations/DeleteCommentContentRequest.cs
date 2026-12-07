using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the DeleteCommentContent operation.
/// </summary>
public sealed record DeleteCommentContentRequest
{
    public required XAmzTargetDeleteCommentContent XAmzTarget { get; init; }
}
