using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the PutCommentReaction operation.
/// </summary>
public sealed record PutCommentReactionRequest
{
    public required XAmzTargetPutCommentReaction XAmzTarget { get; init; }
}
