using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.CommentApi;

/// <summary>
/// The inputs of the GetCommentsForPullRequest operation.
/// </summary>
public sealed record GetCommentsForPullRequest
{
    public required XAmzTargetGetCommentsForPullRequest XAmzTarget { get; init; }
}
