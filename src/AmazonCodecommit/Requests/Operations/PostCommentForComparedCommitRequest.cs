using AmazonCodecommit.Models.Enums;

namespace AmazonCodecommit.Requests.Operations;

/// <summary>
/// The inputs of the PostCommentForComparedCommit operation.
/// </summary>
public sealed record PostCommentForComparedCommitRequest
{
    public required XAmzTargetPostCommentForComparedCommit XAmzTarget { get; init; }
}
