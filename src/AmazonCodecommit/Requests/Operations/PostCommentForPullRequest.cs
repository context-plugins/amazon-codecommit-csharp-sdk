using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the PostCommentForPullRequest operation.
/// </summary>
public sealed record PostCommentForPullRequest
{
    public required XAmzTargetPostCommentForPullRequest XAmzTarget { get; init; }
}
