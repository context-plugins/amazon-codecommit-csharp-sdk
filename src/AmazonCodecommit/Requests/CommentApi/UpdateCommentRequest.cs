using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.CommentApi;

/// <summary>
/// The inputs of the UpdateComment operation.
/// </summary>
public sealed record UpdateCommentRequest
{
    public required XAmzTargetUpdateComment XAmzTarget { get; init; }
}
